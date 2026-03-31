namespace ResearchAutomation.Agents.Core.Orchestrator;

/// <summary>
/// Interface for the research orchestrator that manages entire research workflows
/// </summary>
public interface IResearchOrchestrator
{
    /// <summary>
    /// Initialize the orchestrator and all its agents
    /// </summary>
    Task InitializeAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Execute a complete research workflow
    /// </summary>
    Task<WorkflowResult> ExecuteWorkflowAsync(
        WorkflowDefinition workflow,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Execute a descriptive analysis workflow
    /// </summary>
    Task<WorkflowResult> ExecuteDescriptiveAnalysisAsync(
        DescriptiveAnalysisRequest request,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Execute a model estimation workflow
    /// </summary>
    Task<WorkflowResult> ExecuteModelEstimationAsync(
        ModelEstimationRequest request,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Execute a network analysis workflow
    /// </summary>
    Task<WorkflowResult> ExecuteNetworkAnalysisAsync(
        NetworkAnalysisRequest request,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get the status of a running workflow
    /// </summary>
    WorkflowStatus? GetWorkflowStatus(string workflowId);

    /// <summary>
    /// Cancel a running workflow
    /// </summary>
    Task CancelWorkflowAsync(string workflowId);

    /// <summary>
    /// Get all agent statuses
    /// </summary>
    List<AgentStatus> GetAgentStatuses();

    /// <summary>
    /// Shutdown the orchestrator and all agents
    /// </summary>
    Task ShutdownAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Defines a research workflow with tasks and dependencies
/// </summary>
public class WorkflowDefinition
{
    public string WorkflowId { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<AgentTask> Tasks { get; set; } = new();
    public Dictionary<string, object> Parameters { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Request for descriptive analysis
/// </summary>
public class DescriptiveAnalysisRequest
{
    public string DataFilePath { get; set; } = string.Empty;
    public List<string> Variables { get; set; } = new();
    public List<string>? Countries { get; set; }
    public int? StartYear { get; set; }
    public int? EndYear { get; set; }
    public bool GenerateTimeSeries { get; set; }
    public bool GenerateCorrelations { get; set; }
    public string OutputDirectory { get; set; } = string.Empty;
}

/// <summary>
/// Request for model estimation
/// </summary>
public class ModelEstimationRequest
{
    public string DataFilePath { get; set; } = string.Empty;
    public string DependentVariable { get; set; } = string.Empty;
    public List<string> IndependentVariables { get; set; } = new();
    public string EstimationMethod { get; set; } = "OLS"; // OLS, 2SLS, Panel, etc.
    public List<string>? Countries { get; set; }
    public int? StartYear { get; set; }
    public int? EndYear { get; set; }
    public bool IncludeRobustnessChecks { get; set; }
    public bool GenerateDiagnostics { get; set; }
    public string OutputDirectory { get; set; } = string.Empty;
}

/// <summary>
/// Request for network analysis
/// </summary>
public class NetworkAnalysisRequest
{
    public string DataFilePath { get; set; } = string.Empty;
    public string NetworkType { get; set; } = "Trade"; // Trade, Technology, etc.
    public List<string>? Countries { get; set; }
    public int? Year { get; set; }
    public bool CalculateCentrality { get; set; }
    public bool DetectCommunities { get; set; }
    public bool AnalyzePaths { get; set; }
    public string OutputDirectory { get; set; } = string.Empty;
}

/// <summary>
/// Result of a workflow execution
/// </summary>
public class WorkflowResult
{
    public string WorkflowId { get; set; } = string.Empty;
    public string WorkflowName { get; set; } = string.Empty;
    public WorkflowStatus Status { get; set; } = WorkflowStatus.Pending;
    public List<AgentResult> TaskResults { get; set; } = new();
    public Dictionary<string, object> Outputs { get; set; } = new();
    public List<string> Errors { get; set; } = new();
    public List<string> Warnings { get; set; } = new();
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public TimeSpan Duration => (CompletedAt ?? DateTime.UtcNow) - StartedAt;

    public bool IsSuccess => Status == WorkflowStatus.Completed && !TaskResults.Any(r => !r.IsSuccess);
}

/// <summary>
/// Status of a workflow
/// </summary>
public enum WorkflowStatus
{
    Pending,
    Running,
    Completed,
    Failed,
    Cancelled
}
