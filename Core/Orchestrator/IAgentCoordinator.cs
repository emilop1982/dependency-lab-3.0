namespace ResearchAutomation.Agents.Core.Orchestrator;

/// <summary>
/// Interface for the agent coordinator that manages agents and task assignment
/// </summary>
public interface IAgentCoordinator
{
    /// <summary>
    /// Register an agent with the coordinator
    /// </summary>
    Task RegisterAgentAsync(IResearchAgent agent, CancellationToken cancellationToken = default);

    /// <summary>
    /// Unregister an agent from the coordinator
    /// </summary>
    Task UnregisterAgentAsync(string agentId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get an agent by ID
    /// </summary>
    IResearchAgent? GetAgent(string agentId);

    /// <summary>
    /// Get all registered agents
    /// </summary>
    IReadOnlyList<IResearchAgent> GetAllAgents();

    /// <summary>
    /// Get agents by type
    /// </summary>
    IReadOnlyList<IResearchAgent> GetAgentsByType(AgentType type);

    /// <summary>
    /// Get agents by capability
    /// </summary>
    IReadOnlyList<IResearchAgent> GetAgentsByCapability(AgentCapability capability);

    /// <summary>
    /// Assign a task to an appropriate agent
    /// </summary>
    Task<AgentResult> AssignTaskAsync(AgentTask task, CancellationToken cancellationToken = default);

    /// <summary>
    /// Assign multiple tasks (may execute in parallel or sequence based on dependencies)
    /// </summary>
    Task<List<AgentResult>> AssignTasksAsync(List<AgentTask> tasks, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get the status of all agents
    /// </summary>
    List<AgentStatus> GetAllAgentStatuses();

    /// <summary>
    /// Initialize all registered agents
    /// </summary>
    Task InitializeAllAgentsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Shutdown all registered agents
    /// </summary>
    Task ShutdownAllAgentsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Find the best agent for a task based on capability and current load
    /// </summary>
    IResearchAgent? FindBestAgentForTask(AgentTask task);
}
