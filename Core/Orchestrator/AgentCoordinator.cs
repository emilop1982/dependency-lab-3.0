using System.Collections.Concurrent;

namespace ResearchAutomation.Agents.Core.Orchestrator;

/// <summary>
/// Coordinates agents and manages task assignment
/// </summary>
public class AgentCoordinator : IAgentCoordinator
{
    private readonly ILogger<AgentCoordinator> _logger;
    private readonly IMessageBus _messageBus;
    private readonly ISharedContext _sharedContext;
    private readonly ConcurrentDictionary<string, IResearchAgent> _agents;
    private readonly ConcurrentDictionary<string, List<string>> _capabilityIndex;
    private readonly ConcurrentDictionary<string, List<string>> _typeIndex;
    private readonly object _indexLock = new object();

    public AgentCoordinator(
        ILogger<AgentCoordinator> logger,
        IMessageBus messageBus,
        ISharedContext sharedContext)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _messageBus = messageBus ?? throw new ArgumentNullException(nameof(messageBus));
        _sharedContext = sharedContext ?? throw new ArgumentNullException(nameof(sharedContext));
        _agents = new ConcurrentDictionary<string, IResearchAgent>();
        _capabilityIndex = new ConcurrentDictionary<string, List<string>>();
        _typeIndex = new ConcurrentDictionary<string, List<string>>();
    }

    public async Task RegisterAgentAsync(IResearchAgent agent, CancellationToken cancellationToken = default)
    {
        if (agent == null)
            throw new ArgumentNullException(nameof(agent));

        if (_agents.TryAdd(agent.AgentId, agent))
        {
            // Build indices for fast lookup
            lock (_indexLock)
            {
                // Index by type
                var typeKey = agent.Type.ToString();
                if (!_typeIndex.TryGetValue(typeKey, out var typeList))
                {
                    typeList = new List<string>();
                    _typeIndex[typeKey] = typeList;
                }
                typeList.Add(agent.AgentId);

                // Index by capabilities
                foreach (var capability in agent.Capabilities)
                {
                    var capKey = capability.ToString();
                    if (!_capabilityIndex.TryGetValue(capKey, out var capList))
                    {
                        capList = new List<string>();
                        _capabilityIndex[capKey] = capList;
                    }
                    capList.Add(agent.AgentId);
                }
            }

            _logger.LogInformation(
                "Registered agent {AgentName} ({AgentId}) of type {Type} with {CapCount} capabilities",
                agent.AgentName, agent.AgentId, agent.Type, agent.Capabilities.Count
            );

            // Publish agent registration event
            var message = new AgentMessage(agent.AgentId, "agent.registered", MessageType.SystemEvent)
                .WithPayload("agentId", agent.AgentId)
                .WithPayload("agentName", agent.AgentName)
                .WithPayload("agentType", agent.Type);

            await _messageBus.PublishAsync(message, cancellationToken);
        }
        else
        {
            _logger.LogWarning("Agent {AgentId} is already registered", agent.AgentId);
        }
    }

    public async Task UnregisterAgentAsync(string agentId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(agentId))
            throw new ArgumentException("Agent ID cannot be null or empty", nameof(agentId));

        if (_agents.TryRemove(agentId, out var agent))
        {
            // Remove from indices
            lock (_indexLock)
            {
                var typeKey = agent.Type.ToString();
                if (_typeIndex.TryGetValue(typeKey, out var typeList))
                {
                    typeList.Remove(agentId);
                    if (typeList.Count == 0)
                    {
                        _typeIndex.TryRemove(typeKey, out _);
                    }
                }

                foreach (var capability in agent.Capabilities)
                {
                    var capKey = capability.ToString();
                    if (_capabilityIndex.TryGetValue(capKey, out var capList))
                    {
                        capList.Remove(agentId);
                        if (capList.Count == 0)
                        {
                            _capabilityIndex.TryRemove(capKey, out _);
                        }
                    }
                }
            }

            _logger.LogInformation("Unregistered agent {AgentId}", agentId);

            // Publish agent unregistration event
            var message = new AgentMessage(agentId, "agent.unregistered", MessageType.SystemEvent)
                .WithPayload("agentId", agentId);

            await _messageBus.PublishAsync(message, cancellationToken);
        }
    }

    public IResearchAgent? GetAgent(string agentId)
    {
        _agents.TryGetValue(agentId, out var agent);
        return agent;
    }

    public IReadOnlyList<IResearchAgent> GetAllAgents()
    {
        return _agents.Values.ToList().AsReadOnly();
    }

    public IReadOnlyList<IResearchAgent> GetAgentsByType(AgentType type)
    {
        var typeKey = type.ToString();
        if (_typeIndex.TryGetValue(typeKey, out var agentIds))
        {
            lock (_indexLock)
            {
                return agentIds
                    .Select(id => _agents.TryGetValue(id, out var agent) ? agent : null)
                    .Where(a => a != null)
                    .Cast<IResearchAgent>()
                    .ToList()
                    .AsReadOnly();
            }
        }

        return new List<IResearchAgent>().AsReadOnly();
    }

    public IReadOnlyList<IResearchAgent> GetAgentsByCapability(AgentCapability capability)
    {
        var capKey = capability.ToString();
        if (_capabilityIndex.TryGetValue(capKey, out var agentIds))
        {
            lock (_indexLock)
            {
                return agentIds
                    .Select(id => _agents.TryGetValue(id, out var agent) ? agent : null)
                    .Where(a => a != null)
                    .Cast<IResearchAgent>()
                    .ToList()
                    .AsReadOnly();
            }
        }

        return new List<IResearchAgent>().AsReadOnly();
    }

    public async Task<AgentResult> AssignTaskAsync(AgentTask task, CancellationToken cancellationToken = default)
    {
        if (task == null)
            throw new ArgumentNullException(nameof(task));

        _logger.LogInformation(
            "Assigning task {TaskId} ({TaskType}) with capability {Capability}",
            task.TaskId, task.TaskType, task.RequiredCapability
        );

        // Find the best agent for the task
        var agent = FindBestAgentForTask(task);

        if (agent == null)
        {
            _logger.LogWarning(
                "No suitable agent found for task {TaskId} with capability {Capability}",
                task.TaskId, task.RequiredCapability
            );

            return AgentResult.Failure(
                task.TaskId,
                "Coordinator",
                $"No agent available with capability {task.RequiredCapability}"
            );
        }

        task.AssignedAgentId = agent.AgentId;
        task.AssignedAt = DateTime.UtcNow;
        task.Status = Core.Agents.Base.TaskStatus.Assigned;

        _logger.LogInformation(
            "Assigned task {TaskId} to agent {AgentName} ({AgentId})",
            task.TaskId, agent.AgentName, agent.AgentId
        );

        // Publish task assignment event
        var assignmentMessage = new AgentMessage(agent.AgentId, "task.assigned", MessageType.TaskAssignment)
            .WithPayload("taskId", task.TaskId)
            .WithPayload("agentId", agent.AgentId);

        await _messageBus.PublishAsync(assignmentMessage, cancellationToken);

        // Execute the task
        var result = await agent.ExecuteAsync(task, cancellationToken);

        // Publish task result event
        var resultMessage = new AgentMessage(agent.AgentId, "task.completed", MessageType.TaskResult)
            .WithPayload("taskId", task.TaskId)
            .WithPayload("agentId", agent.AgentId)
            .WithPayload("status", result.Status)
            .WithPayload("result", result);

        await _messageBus.PublishAsync(resultMessage, cancellationToken);

        return result;
    }

    public async Task<List<AgentResult>> AssignTasksAsync(List<AgentTask> tasks, CancellationToken cancellationToken = default)
    {
        if (tasks == null || tasks.Count == 0)
            return new List<AgentResult>();

        _logger.LogInformation("Assigning {TaskCount} tasks", tasks.Count);

        var results = new List<AgentResult>();
        var completedTaskIds = new HashSet<string>();

        // Build dependency graph
        var pendingTasks = new Queue<AgentTask>(tasks.OrderBy(t => t.Priority).Reverse());
        var tasksInProgress = new Dictionary<string, Task<AgentResult>>();

        while (pendingTasks.Count > 0 || tasksInProgress.Count > 0)
        {
            // Find tasks whose dependencies are satisfied
            var readyTasks = new List<AgentTask>();
            var stillPending = new Queue<AgentTask>();

            while (pendingTasks.Count > 0)
            {
                var task = pendingTasks.Dequeue();

                if (task.AreDependenciesSatisfied(completedTaskIds))
                {
                    readyTasks.Add(task);
                }
                else
                {
                    stillPending.Enqueue(task);
                }
            }

            pendingTasks = stillPending;

            // Start executing ready tasks
            foreach (var task in readyTasks)
            {
                var executionTask = AssignTaskAsync(task, cancellationToken);
                tasksInProgress[task.TaskId] = executionTask;
            }

            // Wait for at least one task to complete
            if (tasksInProgress.Count > 0)
            {
                var completedTask = await Task.WhenAny(tasksInProgress.Values);
                var result = await completedTask;
                results.Add(result);

                // Find and remove the completed task
                var completedEntry = tasksInProgress.First(kvp => kvp.Value == completedTask);
                tasksInProgress.Remove(completedEntry.Key);

                if (result.IsSuccess)
                {
                    completedTaskIds.Add(completedEntry.Key);
                }
            }
        }

        _logger.LogInformation(
            "Completed {CompletedCount}/{TotalCount} tasks successfully",
            results.Count(r => r.IsSuccess), results.Count
        );

        return results;
    }

    public List<AgentStatus> GetAllAgentStatuses()
    {
        return _agents.Values
            .Select(a => a.GetStatus())
            .ToList();
    }

    public async Task InitializeAllAgentsAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Initializing {AgentCount} agents", _agents.Count);

        var initTasks = _agents.Values.Select(agent => agent.InitializeAsync(cancellationToken));
        await Task.WhenAll(initTasks);

        _logger.LogInformation("All agents initialized successfully");
    }

    public async Task ShutdownAllAgentsAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Shutting down {AgentCount} agents", _agents.Count);

        var shutdownTasks = _agents.Values.Select(agent => agent.ShutdownAsync(cancellationToken));
        await Task.WhenAll(shutdownTasks);

        _agents.Clear();
        _capabilityIndex.Clear();
        _typeIndex.Clear();

        _logger.LogInformation("All agents shut down successfully");
    }

    public IResearchAgent? FindBestAgentForTask(AgentTask task)
    {
        if (task == null)
            return null;

        // Get agents with the required capability
        var candidateAgents = GetAgentsByCapability(task.RequiredCapability);

        if (candidateAgents.Count == 0)
            return null;

        // Filter to ready agents that can handle the task
        var readyAgents = candidateAgents
            .Where(a => a.State == AgentState.Ready || a.State == AgentState.Waiting)
            .Where(a => a.CanHandle(task))
            .ToList();

        if (readyAgents.Count == 0)
            return null;

        // Select the agent with the fewest queued tasks (load balancing)
        var bestAgent = readyAgents
            .OrderBy(a => a.GetStatus().QueuedTasks)
            .ThenByDescending(a => a.GetStatus().CompletedTasks) // Prefer experienced agents
            .First();

        return bestAgent;
    }
}
