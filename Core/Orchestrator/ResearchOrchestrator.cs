using System.Collections.Concurrent;

namespace ResearchAutomation.Agents.Core.Orchestrator;

/// <summary>
/// Main orchestrator for research automation workflows
/// Coordinates agents to execute complex multi-stage research tasks
/// </summary>
public class ResearchOrchestrator : IResearchOrchestrator
{
    private readonly ILogger<ResearchOrchestrator> _logger;
    private readonly IAgentCoordinator _coordinator;
    private readonly IMessageBus _messageBus;
    private readonly ISharedContext _sharedContext;
    private readonly ConcurrentDictionary<string, WorkflowExecution> _activeWorkflows;
    private readonly ConcurrentDictionary<string, CancellationTokenSource> _workflowCancellations;

    public ResearchOrchestrator(
        ILogger<ResearchOrchestrator> logger,
        IAgentCoordinator coordinator,
        IMessageBus messageBus,
        ISharedContext sharedContext)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _coordinator = coordinator ?? throw new ArgumentNullException(nameof(coordinator));
        _messageBus = messageBus ?? throw new ArgumentNullException(nameof(messageBus));
        _sharedContext = sharedContext ?? throw new ArgumentNullException(nameof(sharedContext));
        _activeWorkflows = new ConcurrentDictionary<string, WorkflowExecution>();
        _workflowCancellations = new ConcurrentDictionary<string, CancellationTokenSource>();
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Initializing Research Orchestrator");

        // Initialize all agents
        await _coordinator.InitializeAllAgentsAsync(cancellationToken);

        // Subscribe to workflow events
        _messageBus.Subscribe("workflow.*", HandleWorkflowEvent);

        _logger.LogInformation("Research Orchestrator initialized successfully");
    }

    public async Task<WorkflowResult> ExecuteWorkflowAsync(
        WorkflowDefinition workflow,
        CancellationToken cancellationToken = default)
    {
        if (workflow == null)
            throw new ArgumentNullException(nameof(workflow));

        _logger.LogInformation(
            "Starting workflow {WorkflowId}: {WorkflowName}",
            workflow.WorkflowId, workflow.Name
        );

        var execution = new WorkflowExecution
        {
            WorkflowId = workflow.WorkflowId,
            WorkflowName = workflow.Name,
            Status = WorkflowStatus.Running,
            StartedAt = DateTime.UtcNow
        };

        _activeWorkflows[workflow.WorkflowId] = execution;

        // Create workflow-specific context
        var workflowContext = _sharedContext.CreateScope(workflow.WorkflowId);

        // Store workflow parameters in context
        foreach (var param in workflow.Parameters)
        {
            workflowContext.Set(param.Key, param.Value);
        }

        // Create cancellation token for this workflow
        var workflowCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        _workflowCancellations[workflow.WorkflowId] = workflowCts;

        var result = new WorkflowResult
        {
            WorkflowId = workflow.WorkflowId,
            WorkflowName = workflow.Name,
            Status = WorkflowStatus.Running,
            StartedAt = execution.StartedAt
        };

        try
        {
            // Set workflow ID on all tasks
            foreach (var task in workflow.Tasks)
            {
                task.WorkflowId = workflow.WorkflowId;
                task.Context["workflowId"] = workflow.WorkflowId;
            }

            // Execute all tasks through the coordinator
            var taskResults = await _coordinator.AssignTasksAsync(workflow.Tasks, workflowCts.Token);

            result.TaskResults = taskResults;

            // Check for errors
            var failedTasks = taskResults.Where(r => !r.IsSuccess).ToList();
            if (failedTasks.Any())
            {
                result.Status = WorkflowStatus.Failed;
                result.Errors = failedTasks
                    .Where(r => r.Error != null)
                    .Select(r => r.Error!.Message)
                    .ToList();

                _logger.LogWarning(
                    "Workflow {WorkflowId} completed with {FailedCount} failed tasks",
                    workflow.WorkflowId, failedTasks.Count
                );
            }
            else
            {
                result.Status = WorkflowStatus.Completed;
                _logger.LogInformation("Workflow {WorkflowId} completed successfully", workflow.WorkflowId);
            }

            // Collect outputs from task results
            foreach (var taskResult in taskResults)
            {
                foreach (var kvp in taskResult.Data)
                {
                    result.Outputs[kvp.Key] = kvp.Value;
                }

                result.Warnings.AddRange(taskResult.Warnings);
            }
        }
        catch (OperationCanceledException)
        {
            result.Status = WorkflowStatus.Cancelled;
            _logger.LogInformation("Workflow {WorkflowId} was cancelled", workflow.WorkflowId);
        }
        catch (Exception ex)
        {
            result.Status = WorkflowStatus.Failed;
            result.Errors.Add(ex.Message);
            _logger.LogError(ex, "Workflow {WorkflowId} failed with exception", workflow.WorkflowId);
        }
        finally
        {
            result.CompletedAt = DateTime.UtcNow;
            execution.Status = result.Status;
            execution.CompletedAt = result.CompletedAt;

            // Cleanup
            _activeWorkflows.TryRemove(workflow.WorkflowId, out _);
            _workflowCancellations.TryRemove(workflow.WorkflowId, out _);
            _sharedContext.RemoveScope(workflow.WorkflowId);
            workflowCts.Dispose();
        }

        // Publish workflow completion event
        var completionMessage = new AgentMessage("Orchestrator", "workflow.completed", MessageType.WorkflowEvent)
            .WithPayload("workflowId", workflow.WorkflowId)
            .WithPayload("status", result.Status)
            .WithPayload("duration", result.Duration.TotalSeconds);

        await _messageBus.PublishAsync(completionMessage);

        return result;
    }

    public async Task<WorkflowResult> ExecuteDescriptiveAnalysisAsync(
        DescriptiveAnalysisRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating descriptive analysis workflow");

        var workflow = new WorkflowDefinition
        {
            Name = "Descriptive Analysis",
            Description = "Comprehensive descriptive analysis of research data"
        };

        var tasks = new List<AgentTask>();

        // Task 1: Load data
        var loadTask = new AgentTask("LoadData", AgentCapability.LoadCSV)
            .WithParameter("filePath", request.DataFilePath)
            .WithParameter("outputKey", "loadedData")
            .WithPriority(TaskPriority.High);
        tasks.Add(loadTask);

        // Task 2: Validate data
        var validateTask = new AgentTask("ValidateData", AgentCapability.ValidateData)
            .WithDependency(loadTask.TaskId)
            .WithParameter("dataKey", "loadedData")
            .WithPriority(TaskPriority.High);
        tasks.Add(validateTask);

        // Task 3: Descriptive statistics
        var descriptiveTask = new AgentTask("DescriptiveStats", AgentCapability.DescriptiveStatistics)
            .WithDependency(validateTask.TaskId)
            .WithParameter("dataKey", "loadedData")
            .WithParameter("variables", request.Variables)
            .WithParameter("countries", request.Countries)
            .WithParameter("startYear", request.StartYear)
            .WithParameter("endYear", request.EndYear)
            .WithPriority(TaskPriority.Normal);
        tasks.Add(descriptiveTask);

        // Task 4: Time series analysis (optional)
        if (request.GenerateTimeSeries)
        {
            var timeSeriesTask = new AgentTask("TimeSeriesAnalysis", AgentCapability.TimeSeriesAnalysis)
                .WithDependency(validateTask.TaskId)
                .WithParameter("dataKey", "loadedData")
                .WithParameter("variables", request.Variables)
                .WithParameter("countries", request.Countries)
                .WithParameter("startYear", request.StartYear)
                .WithParameter("endYear", request.EndYear)
                .WithPriority(TaskPriority.Normal);
            tasks.Add(timeSeriesTask);
        }

        // Task 5: Correlation analysis (optional)
        if (request.GenerateCorrelations)
        {
            var correlationTask = new AgentTask("CorrelationAnalysis", AgentCapability.CorrelationAnalysis)
                .WithDependency(validateTask.TaskId)
                .WithParameter("dataKey", "loadedData")
                .WithParameter("variables", request.Variables)
                .WithParameter("countries", request.Countries)
                .WithPriority(TaskPriority.Normal);
            tasks.Add(correlationTask);
        }

        // Task 6: Generate report
        var reportTask = new AgentTask("GenerateReport", AgentCapability.CompileReport)
            .WithParameter("outputDirectory", request.OutputDirectory)
            .WithParameter("reportType", "DescriptiveAnalysis")
            .WithPriority(TaskPriority.Normal);

        // Add dependencies on all analysis tasks
        foreach (var task in tasks.Where(t => t.TaskType.Contains("Analysis") || t.TaskType.Contains("Stats")))
        {
            reportTask.WithDependency(task.TaskId);
        }

        tasks.Add(reportTask);

        workflow.Tasks = tasks;

        return await ExecuteWorkflowAsync(workflow, cancellationToken);
    }

    public async Task<WorkflowResult> ExecuteModelEstimationAsync(
        ModelEstimationRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating model estimation workflow");

        var workflow = new WorkflowDefinition
        {
            Name = "Model Estimation",
            Description = $"Econometric model estimation using {request.EstimationMethod}"
        };

        var tasks = new List<AgentTask>();

        // Task 1: Load data
        var loadTask = new AgentTask("LoadData", AgentCapability.LoadCSV)
            .WithParameter("filePath", request.DataFilePath)
            .WithParameter("outputKey", "loadedData")
            .WithPriority(TaskPriority.High);
        tasks.Add(loadTask);

        // Task 2: Validate data
        var validateTask = new AgentTask("ValidateData", AgentCapability.ValidateData)
            .WithDependency(loadTask.TaskId)
            .WithParameter("dataKey", "loadedData")
            .WithPriority(TaskPriority.High);
        tasks.Add(validateTask);

        // Task 3: Model estimation based on method
        AgentCapability estimationCapability = request.EstimationMethod.ToUpper() switch
        {
            "OLS" => AgentCapability.OLSEstimation,
            "2SLS" => AgentCapability.TwoSLSEstimation,
            "PANEL" => AgentCapability.PanelDataEstimation,
            "QUANTILE" => AgentCapability.QuantileRegression,
            _ => AgentCapability.OLSEstimation
        };

        var estimationTask = new AgentTask("ModelEstimation", estimationCapability)
            .WithDependency(validateTask.TaskId)
            .WithParameter("dataKey", "loadedData")
            .WithParameter("dependentVariable", request.DependentVariable)
            .WithParameter("independentVariables", request.IndependentVariables)
            .WithParameter("countries", request.Countries)
            .WithParameter("startYear", request.StartYear)
            .WithParameter("endYear", request.EndYear)
            .WithParameter("outputKey", "modelResults")
            .WithPriority(TaskPriority.High);
        tasks.Add(estimationTask);

        // Task 4: Diagnostics (optional)
        if (request.GenerateDiagnostics)
        {
            var diagnosticTask = new AgentTask("DiagnosticTests", AgentCapability.DiagnosticTests)
                .WithDependency(estimationTask.TaskId)
                .WithParameter("modelResultsKey", "modelResults")
                .WithPriority(TaskPriority.Normal);
            tasks.Add(diagnosticTask);
        }

        // Task 5: Robustness checks (optional)
        if (request.IncludeRobustnessChecks)
        {
            var robustnessTask = new AgentTask("RobustnessChecks", AgentCapability.RobustnessChecks)
                .WithDependency(estimationTask.TaskId)
                .WithParameter("modelResultsKey", "modelResults")
                .WithParameter("dataKey", "loadedData")
                .WithPriority(TaskPriority.Normal);
            tasks.Add(robustnessTask);
        }

        // Task 6: Generate results table
        var tableTask = new AgentTask("GenerateTable", AgentCapability.GenerateTables)
            .WithDependency(estimationTask.TaskId)
            .WithParameter("modelResultsKey", "modelResults")
            .WithParameter("outputDirectory", request.OutputDirectory)
            .WithPriority(TaskPriority.Normal);
        tasks.Add(tableTask);

        workflow.Tasks = tasks;

        return await ExecuteWorkflowAsync(workflow, cancellationToken);
    }

    public async Task<WorkflowResult> ExecuteNetworkAnalysisAsync(
        NetworkAnalysisRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating network analysis workflow");

        var workflow = new WorkflowDefinition
        {
            Name = "Network Analysis",
            Description = $"{request.NetworkType} network analysis"
        };

        var tasks = new List<AgentTask>();

        // Task 1: Load data
        var loadTask = new AgentTask("LoadData", AgentCapability.LoadCSV)
            .WithParameter("filePath", request.DataFilePath)
            .WithParameter("outputKey", "loadedData")
            .WithPriority(TaskPriority.High);
        tasks.Add(loadTask);

        // Task 2: Build network
        var networkTask = new AgentTask("BuildNetwork", AgentCapability.BuildNetworks)
            .WithDependency(loadTask.TaskId)
            .WithParameter("dataKey", "loadedData")
            .WithParameter("networkType", request.NetworkType)
            .WithParameter("countries", request.Countries)
            .WithParameter("year", request.Year)
            .WithParameter("outputKey", "network")
            .WithPriority(TaskPriority.High);
        tasks.Add(networkTask);

        // Task 3: Calculate centrality (optional)
        if (request.CalculateCentrality)
        {
            var centralityTask = new AgentTask("CalculateCentrality", AgentCapability.CalculateCentrality)
                .WithDependency(networkTask.TaskId)
                .WithParameter("networkKey", "network")
                .WithPriority(TaskPriority.Normal);
            tasks.Add(centralityTask);
        }

        // Task 4: Detect communities (optional)
        if (request.DetectCommunities)
        {
            var communityTask = new AgentTask("DetectCommunities", AgentCapability.DetectCommunities)
                .WithDependency(networkTask.TaskId)
                .WithParameter("networkKey", "network")
                .WithPriority(TaskPriority.Normal);
            tasks.Add(communityTask);
        }

        // Task 5: Visualize network
        var vizTask = new AgentTask("VisualizeNetwork", AgentCapability.VisualizeNetworks)
            .WithDependency(networkTask.TaskId)
            .WithParameter("networkKey", "network")
            .WithParameter("outputDirectory", request.OutputDirectory)
            .WithPriority(TaskPriority.Normal);
        tasks.Add(vizTask);

        workflow.Tasks = tasks;

        return await ExecuteWorkflowAsync(workflow, cancellationToken);
    }

    public WorkflowStatus? GetWorkflowStatus(string workflowId)
    {
        if (_activeWorkflows.TryGetValue(workflowId, out var execution))
        {
            return execution.Status;
        }
        return null;
    }

    public async Task CancelWorkflowAsync(string workflowId)
    {
        if (_workflowCancellations.TryGetValue(workflowId, out var cts))
        {
            _logger.LogInformation("Cancelling workflow {WorkflowId}", workflowId);
            cts.Cancel();

            // Publish cancellation event
            var message = new AgentMessage("Orchestrator", "workflow.cancelled", MessageType.WorkflowEvent)
                .WithPayload("workflowId", workflowId);

            await _messageBus.PublishAsync(message);
        }
    }

    public List<AgentStatus> GetAgentStatuses()
    {
        return _coordinator.GetAllAgentStatuses();
    }

    public async Task ShutdownAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Shutting down Research Orchestrator");

        // Cancel all active workflows
        foreach (var workflowId in _activeWorkflows.Keys.ToList())
        {
            await CancelWorkflowAsync(workflowId);
        }

        // Shutdown all agents
        await _coordinator.ShutdownAllAgentsAsync(cancellationToken);

        _logger.LogInformation("Research Orchestrator shutdown complete");
    }

    private Task HandleWorkflowEvent(AgentMessage message)
    {
        _logger.LogDebug(
            "Workflow event: {Topic} from {SenderId}",
            message.Topic, message.SenderId
        );
        return Task.CompletedTask;
    }

    private class WorkflowExecution
    {
        public string WorkflowId { get; set; } = string.Empty;
        public string WorkflowName { get; set; } = string.Empty;
        public WorkflowStatus Status { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
    }
}
