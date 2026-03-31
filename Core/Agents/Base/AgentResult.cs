namespace ResearchAutomation.Agents.Core.Agents.Base;

/// <summary>
/// Represents the result of a task execution
/// </summary>
public class AgentResult
{
    /// <summary>
    /// ID of the task that produced this result
    /// </summary>
    public string TaskId { get; set; }

    /// <summary>
    /// ID of the agent that executed the task
    /// </summary>
    public string AgentId { get; set; }

    /// <summary>
    /// Status of the execution
    /// </summary>
    public ResultStatus Status { get; set; }

    /// <summary>
    /// Output data from the task
    /// </summary>
    public Dictionary<string, object> Data { get; set; }

    /// <summary>
    /// Error information if the task failed
    /// </summary>
    public ErrorInfo? Error { get; set; }

    /// <summary>
    /// Warnings generated during execution
    /// </summary>
    public List<string> Warnings { get; set; }

    /// <summary>
    /// Execution metrics
    /// </summary>
    public ExecutionMetrics Metrics { get; set; }

    /// <summary>
    /// When the result was created
    /// </summary>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// Additional metadata
    /// </summary>
    public Dictionary<string, string> Metadata { get; set; }

    public AgentResult()
    {
        TaskId = string.Empty;
        AgentId = string.Empty;
        Data = new Dictionary<string, object>();
        Warnings = new List<string>();
        Metrics = new ExecutionMetrics();
        Metadata = new Dictionary<string, string>();
        Timestamp = DateTime.UtcNow;
        Status = ResultStatus.Success;
    }

    public AgentResult(string taskId, string agentId) : this()
    {
        TaskId = taskId;
        AgentId = agentId;
    }

    /// <summary>
    /// Create a successful result
    /// </summary>
    public static AgentResult Success(string taskId, string agentId)
    {
        return new AgentResult(taskId, agentId)
        {
            Status = ResultStatus.Success
        };
    }

    /// <summary>
    /// Create a failed result
    /// </summary>
    public static AgentResult Failure(string taskId, string agentId, string errorMessage, Exception? exception = null)
    {
        return new AgentResult(taskId, agentId)
        {
            Status = ResultStatus.Failed,
            Error = new ErrorInfo
            {
                Message = errorMessage,
                Exception = exception?.ToString(),
                ErrorCode = "TASK_FAILED"
            }
        };
    }

    /// <summary>
    /// Create a cancelled result
    /// </summary>
    public static AgentResult Cancelled(string taskId, string agentId)
    {
        return new AgentResult(taskId, agentId)
        {
            Status = ResultStatus.Cancelled
        };
    }

    /// <summary>
    /// Add output data
    /// </summary>
    public AgentResult WithData(string key, object value)
    {
        Data[key] = value;
        return this;
    }

    /// <summary>
    /// Add a warning
    /// </summary>
    public AgentResult WithWarning(string warning)
    {
        Warnings.Add(warning);
        return this;
    }

    /// <summary>
    /// Add metadata
    /// </summary>
    public AgentResult WithMetadata(string key, string value)
    {
        Metadata[key] = value;
        return this;
    }

    /// <summary>
    /// Get typed data from the result
    /// </summary>
    public T? GetData<T>(string key)
    {
        if (Data.TryGetValue(key, out var value) && value is T typedValue)
        {
            return typedValue;
        }
        return default;
    }

    /// <summary>
    /// Check if the result is successful
    /// </summary>
    public bool IsSuccess => Status == ResultStatus.Success || Status == ResultStatus.PartialSuccess;

    /// <summary>
    /// Check if the result has errors
    /// </summary>
    public bool HasError => Error != null;
}

/// <summary>
/// Error information for failed tasks
/// </summary>
public class ErrorInfo
{
    public string Message { get; set; } = string.Empty;
    public string ErrorCode { get; set; } = string.Empty;
    public string? Exception { get; set; }
    public string? StackTrace { get; set; }
    public Dictionary<string, object> Details { get; set; } = new();
}

/// <summary>
/// Execution metrics for a task
/// </summary>
public class ExecutionMetrics
{
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public TimeSpan Duration => EndTime - StartTime;
    public long MemoryUsedBytes { get; set; }
    public int RetryCount { get; set; }
    public Dictionary<string, double> CustomMetrics { get; set; } = new();
}
