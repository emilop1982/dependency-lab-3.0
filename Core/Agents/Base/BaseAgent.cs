namespace ResearchAutomation.Agents.Core.Agents.Base;

/// <summary>
/// Base abstract class for all research agents
/// Provides common functionality and enforces the agent contract
/// </summary>
public abstract class BaseAgent : IResearchAgent
{
    protected readonly ILogger _logger;
    private readonly object _stateLock = new object();
    private AgentState _state;
    private int _queuedTasks;
    private int _completedTasks;
    private int _failedTasks;
    private DateTime _lastActivityTime;

    public string AgentId { get; }
    public string AgentName { get; }
    public abstract AgentType Type { get; }

    public AgentState State
    {
        get
        {
            lock (_stateLock)
            {
                return _state;
            }
        }
        protected set
        {
            lock (_stateLock)
            {
                _state = value;
                _lastActivityTime = DateTime.UtcNow;
            }
        }
    }

    public abstract IReadOnlyList<AgentCapability> Capabilities { get; }

    protected BaseAgent(ILogger logger, string? agentName = null)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        AgentId = Guid.NewGuid().ToString();
        AgentName = agentName ?? GetType().Name;
        _state = AgentState.Uninitialized;
        _lastActivityTime = DateTime.UtcNow;
    }

    public virtual async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Initializing agent {AgentName} ({AgentId})", AgentName, AgentId);
        State = AgentState.Initializing;

        try
        {
            await OnInitializeAsync(cancellationToken);
            State = AgentState.Ready;
            _logger.LogInformation("Agent {AgentName} initialized successfully", AgentName);
        }
        catch (Exception ex)
        {
            State = AgentState.Error;
            _logger.LogError(ex, "Failed to initialize agent {AgentName}", AgentName);
            throw;
        }
    }

    public async Task<AgentResult> ExecuteAsync(AgentTask task, CancellationToken cancellationToken = default)
    {
        if (State != AgentState.Ready && State != AgentState.Waiting)
        {
            return AgentResult.Failure(
                task.TaskId,
                AgentId,
                $"Agent is not ready to execute tasks. Current state: {State}"
            );
        }

        if (!CanHandle(task))
        {
            return AgentResult.Failure(
                task.TaskId,
                AgentId,
                $"Agent cannot handle task of type {task.TaskType}"
            );
        }

        _logger.LogInformation(
            "Agent {AgentName} starting execution of task {TaskId} ({TaskType})",
            AgentName, task.TaskId, task.TaskType
        );

        State = AgentState.Busy;
        task.Status = TaskStatus.Running;
        task.StartedAt = DateTime.UtcNow;

        var metrics = new ExecutionMetrics
        {
            StartTime = DateTime.UtcNow
        };

        AgentResult result;

        try
        {
            // Check for timeout
            var timeoutToken = task.Timeout.HasValue
                ? CancellationTokenSource.CreateLinkedTokenSource(
                    cancellationToken,
                    new CancellationTokenSource(task.Timeout.Value).Token
                ).Token
                : cancellationToken;

            // Execute the actual task
            result = await ExecuteTaskAsync(task, timeoutToken);
            result.Metrics = metrics;

            if (result.IsSuccess)
            {
                task.Status = TaskStatus.Completed;
                IncrementCompletedTasks();
                _logger.LogInformation(
                    "Agent {AgentName} completed task {TaskId} successfully",
                    AgentName, task.TaskId
                );
            }
            else
            {
                task.Status = TaskStatus.Failed;
                IncrementFailedTasks();
                _logger.LogWarning(
                    "Agent {AgentName} failed task {TaskId}: {Error}",
                    AgentName, task.TaskId, result.Error?.Message
                );
            }
        }
        catch (OperationCanceledException) when (task.Timeout.HasValue)
        {
            task.Status = TaskStatus.Timeout;
            IncrementFailedTasks();
            result = AgentResult.Failure(task.TaskId, AgentId, "Task execution timeout");
            result.Status = ResultStatus.Timeout;
            _logger.LogWarning("Agent {AgentName} task {TaskId} timed out", AgentName, task.TaskId);
        }
        catch (OperationCanceledException)
        {
            task.Status = TaskStatus.Cancelled;
            result = AgentResult.Cancelled(task.TaskId, AgentId);
            _logger.LogInformation("Agent {AgentName} task {TaskId} was cancelled", AgentName, task.TaskId);
        }
        catch (Exception ex)
        {
            task.Status = TaskStatus.Failed;
            IncrementFailedTasks();
            result = AgentResult.Failure(task.TaskId, AgentId, ex.Message, ex);
            _logger.LogError(ex, "Agent {AgentName} encountered error executing task {TaskId}", AgentName, task.TaskId);
        }
        finally
        {
            metrics.EndTime = DateTime.UtcNow;
            task.CompletedAt = DateTime.UtcNow;
            State = AgentState.Ready;
        }

        return result;
    }

    public virtual bool CanHandle(AgentTask task)
    {
        return Capabilities.Contains(task.RequiredCapability);
    }

    public AgentStatus GetStatus()
    {
        lock (_stateLock)
        {
            return new AgentStatus
            {
                AgentId = AgentId,
                AgentName = AgentName,
                Type = Type,
                State = State,
                QueuedTasks = _queuedTasks,
                CompletedTasks = _completedTasks,
                FailedTasks = _failedTasks,
                LastActivityTime = _lastActivityTime,
                Metrics = GetCustomMetrics()
            };
        }
    }

    public virtual async Task ShutdownAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Shutting down agent {AgentName}", AgentName);
        State = AgentState.ShuttingDown;

        try
        {
            await OnShutdownAsync(cancellationToken);
            State = AgentState.Shutdown;
            _logger.LogInformation("Agent {AgentName} shutdown complete", AgentName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during agent {AgentName} shutdown", AgentName);
            throw;
        }
    }

    // Protected virtual methods for derived classes to override

    /// <summary>
    /// Override this method to provide custom initialization logic
    /// </summary>
    protected virtual Task OnInitializeAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    /// <summary>
    /// Override this method to implement the actual task execution logic
    /// </summary>
    protected abstract Task<AgentResult> ExecuteTaskAsync(AgentTask task, CancellationToken cancellationToken);

    /// <summary>
    /// Override this method to provide custom shutdown logic
    /// </summary>
    protected virtual Task OnShutdownAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    /// <summary>
    /// Override this method to provide custom metrics
    /// </summary>
    protected virtual Dictionary<string, object> GetCustomMetrics()
    {
        return new Dictionary<string, object>();
    }

    // Helper methods for task tracking

    protected void IncrementQueuedTasks()
    {
        lock (_stateLock)
        {
            _queuedTasks++;
            _lastActivityTime = DateTime.UtcNow;
        }
    }

    protected void DecrementQueuedTasks()
    {
        lock (_stateLock)
        {
            _queuedTasks = Math.Max(0, _queuedTasks - 1);
            _lastActivityTime = DateTime.UtcNow;
        }
    }

    protected void IncrementCompletedTasks()
    {
        lock (_stateLock)
        {
            _completedTasks++;
            _lastActivityTime = DateTime.UtcNow;
        }
    }

    protected void IncrementFailedTasks()
    {
        lock (_stateLock)
        {
            _failedTasks++;
            _lastActivityTime = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// Helper method to validate required parameters in a task
    /// </summary>
    protected bool ValidateParameters(AgentTask task, params string[] requiredParams)
    {
        foreach (var param in requiredParams)
        {
            if (!task.Parameters.ContainsKey(param))
            {
                _logger.LogWarning(
                    "Task {TaskId} missing required parameter: {Parameter}",
                    task.TaskId, param
                );
                return false;
            }
        }
        return true;
    }

    /// <summary>
    /// Helper method to get a typed parameter from a task
    /// </summary>
    protected T? GetParameter<T>(AgentTask task, string key, T? defaultValue = default)
    {
        if (task.Parameters.TryGetValue(key, out var value))
        {
            try
            {
                if (value is T typedValue)
                {
                    return typedValue;
                }

                // Try to convert
                return (T)Convert.ChangeType(value, typeof(T));
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Failed to convert parameter {Key} to type {Type}",
                    key, typeof(T).Name
                );
            }
        }

        return defaultValue;
    }
}
