namespace ResearchAutomation.Agents.Core.Agents.Base;

/// <summary>
/// Represents a task to be executed by an agent
/// </summary>
public class AgentTask
{
    /// <summary>
    /// Unique identifier for this task
    /// </summary>
    public string TaskId { get; set; }

    /// <summary>
    /// Type of task
    /// </summary>
    public string TaskType { get; set; }

    /// <summary>
    /// Required capability to execute this task
    /// </summary>
    public AgentCapability RequiredCapability { get; set; }

    /// <summary>
    /// Task priority
    /// </summary>
    public TaskPriority Priority { get; set; }

    /// <summary>
    /// Input parameters for the task
    /// </summary>
    public Dictionary<string, object> Parameters { get; set; }

    /// <summary>
    /// Context data shared across tasks
    /// </summary>
    public Dictionary<string, object> Context { get; set; }

    /// <summary>
    /// Dependencies - tasks that must complete before this one
    /// </summary>
    public List<string> Dependencies { get; set; }

    /// <summary>
    /// Current status of the task
    /// </summary>
    public TaskStatus Status { get; set; }

    /// <summary>
    /// When the task was created
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// When the task was assigned to an agent
    /// </summary>
    public DateTime? AssignedAt { get; set; }

    /// <summary>
    /// When the task started executing
    /// </summary>
    public DateTime? StartedAt { get; set; }

    /// <summary>
    /// When the task completed
    /// </summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>
    /// Timeout for task execution (optional)
    /// </summary>
    public TimeSpan? Timeout { get; set; }

    /// <summary>
    /// ID of the agent assigned to this task
    /// </summary>
    public string? AssignedAgentId { get; set; }

    /// <summary>
    /// Workflow ID this task belongs to
    /// </summary>
    public string? WorkflowId { get; set; }

    /// <summary>
    /// Additional metadata
    /// </summary>
    public Dictionary<string, string> Metadata { get; set; }

    public AgentTask()
    {
        TaskId = Guid.NewGuid().ToString();
        TaskType = string.Empty;
        Parameters = new Dictionary<string, object>();
        Context = new Dictionary<string, object>();
        Dependencies = new List<string>();
        Metadata = new Dictionary<string, string>();
        Status = TaskStatus.Pending;
        Priority = TaskPriority.Normal;
        CreatedAt = DateTime.UtcNow;
    }

    public AgentTask(string taskType, AgentCapability requiredCapability) : this()
    {
        TaskType = taskType;
        RequiredCapability = requiredCapability;
    }

    /// <summary>
    /// Add a parameter to the task
    /// </summary>
    public AgentTask WithParameter(string key, object value)
    {
        Parameters[key] = value;
        return this;
    }

    /// <summary>
    /// Add context data to the task
    /// </summary>
    public AgentTask WithContext(string key, object value)
    {
        Context[key] = value;
        return this;
    }

    /// <summary>
    /// Set task priority
    /// </summary>
    public AgentTask WithPriority(TaskPriority priority)
    {
        Priority = priority;
        return this;
    }

    /// <summary>
    /// Add a dependency
    /// </summary>
    public AgentTask WithDependency(string taskId)
    {
        if (!Dependencies.Contains(taskId))
        {
            Dependencies.Add(taskId);
        }
        return this;
    }

    /// <summary>
    /// Set workflow ID
    /// </summary>
    public AgentTask WithWorkflow(string workflowId)
    {
        WorkflowId = workflowId;
        return this;
    }

    /// <summary>
    /// Set timeout
    /// </summary>
    public AgentTask WithTimeout(TimeSpan timeout)
    {
        Timeout = timeout;
        return this;
    }

    /// <summary>
    /// Check if all dependencies are satisfied
    /// </summary>
    public bool AreDependenciesSatisfied(HashSet<string> completedTasks)
    {
        return Dependencies.All(dep => completedTasks.Contains(dep));
    }
}
