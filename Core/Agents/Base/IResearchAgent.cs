namespace ResearchAutomation.Agents.Core.Agents.Base;

/// <summary>
/// Base interface that all research agents must implement
/// </summary>
public interface IResearchAgent
{
    /// <summary>
    /// Unique identifier for the agent instance
    /// </summary>
    string AgentId { get; }

    /// <summary>
    /// Human-readable name of the agent
    /// </summary>
    string AgentName { get; }

    /// <summary>
    /// Type of agent (e.g., DataLoader, ModelEstimator, etc.)
    /// </summary>
    AgentType Type { get; }

    /// <summary>
    /// Current state of the agent
    /// </summary>
    AgentState State { get; }

    /// <summary>
    /// Capabilities this agent provides
    /// </summary>
    IReadOnlyList<AgentCapability> Capabilities { get; }

    /// <summary>
    /// Initialize the agent with necessary resources
    /// </summary>
    Task InitializeAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Execute a task assigned to this agent
    /// </summary>
    /// <param name="task">The task to execute</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Result of the task execution</returns>
    Task<AgentResult> ExecuteAsync(AgentTask task, CancellationToken cancellationToken = default);

    /// <summary>
    /// Check if this agent can handle a specific task
    /// </summary>
    /// <param name="task">The task to evaluate</param>
    /// <returns>True if the agent can handle the task</returns>
    bool CanHandle(AgentTask task);

    /// <summary>
    /// Get the current status of the agent
    /// </summary>
    AgentStatus GetStatus();

    /// <summary>
    /// Shutdown the agent and cleanup resources
    /// </summary>
    Task ShutdownAsync(CancellationToken cancellationToken = default);
}
