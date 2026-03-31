namespace ResearchAutomation.Agents.Core.Agents.Base;

/// <summary>
/// Types of agents in the research automation system
/// </summary>
public enum AgentType
{
    // Data Agents
    DataLoader,
    DataValidator,
    DataTransformer,
    DataExporter,
    DataCleaner,

    // Analysis Agents
    DescriptiveAnalyzer,
    TimeSeriesAnalyzer,
    CorrelationAnalyzer,
    StatisticalTester,

    // Modeling Agents
    RExecutor,
    OLSEstimator,
    TwoSLSEstimator,
    PanelDataEstimator,
    QuantileRegressionEstimator,
    RobustnessChecker,
    DiagnosticAnalyzer,
    ModelComparer,
    PredictionGenerator,
    CounterfactualAnalyzer,
    SensitivityAnalyzer,
    StructuralBreakDetector,
    CausalInferenceAnalyzer,
    MachineLearningPredictor,
    BayesianEstimator,
    SpatialEconometricsAnalyzer,
    DynamicPanelEstimator,
    ThresholdEffectAnalyzer,

    // Validation Agents
    ResultValidator,
    AssumptionChecker,
    DataQualityMonitor,
    OutlierDetector,
    MissingDataHandler,

    // Reporting Agents
    TableGenerator,
    ChartGenerator,
    ReportCompiler,
    LaTeXExporter,
    DashboardBuilder,
    HTMLReportGenerator,
    Reporting,
    ClaudeReportGenerator,
    AnalysisContextRetriever,
    LiteratureRAGRetriever,

    // Network Analysis Agents
    NetworkBuilder,
    CentralityCalculator,
    CommunityDetector,
    PathAnalyzer,
    NetworkVisualizer,
    TemporalNetworkAnalyzer,

    // Orchestration
    Coordinator,
    WorkflowManager,
    ResourceAllocator
}

/// <summary>
/// Current state of an agent
/// </summary>
public enum AgentState
{
    Uninitialized,
    Initializing,
    Ready,
    Busy,
    Waiting,
    Error,
    ShuttingDown,
    Shutdown
}

/// <summary>
/// Capabilities that agents can provide
/// </summary>
public enum AgentCapability
{
    // Data Operations
    LoadCSV,
    LoadExcel,
    ValidateData,
    TransformData,
    ExportData,
    CleanData,
    DataRetrieval,
    DataTransformation,

    // Analysis
    DescriptiveStatistics,
    TimeSeriesAnalysis,
    CorrelationAnalysis,
    HypothesisTesting,

    // Modeling
    ExecuteRScript,
    OLSEstimation,
    TwoSLSEstimation,
    PanelDataEstimation,
    QuantileRegression,
    RobustnessChecks,
    DiagnosticTests,
    ModelComparison,
    GeneratePredictions,
    CounterfactualAnalysis,
    SensitivityAnalysis,
    StructuralBreakDetection,
    CausalInference,
    MachineLearningPrediction,
    BayesianEstimation,
    SpatialEconometrics,
    DynamicPanelEstimation,
    ThresholdEffectAnalysis,

    // Validation
    ValidateResults,
    CheckAssumptions,
    MonitorDataQuality,
    DetectOutliers,
    HandleMissingData,

    // Reporting
    GenerateTables,
    GenerateCharts,
    CompileReport,
    ExportLaTeX,
    BuildDashboard,
    GenerateHTMLReport,
    GenerateAIReport,
    InterpretResults,
    SummarizeFindings,
    FormatCitations,
    ParseReferences,
    SearchLiterature,
    RetrievePaperChunks,

    // Network Analysis
    BuildNetworks,
    CalculateCentrality,
    DetectCommunities,
    AnalyzePaths,
    VisualizeNetworks,
    AnalyzeTemporalNetworks,

    // Orchestration
    CoordinateAgents,
    ManageWorkflows,
    AllocateResources
}

/// <summary>
/// Priority levels for tasks
/// </summary>
public enum TaskPriority
{
    Low = 0,
    Normal = 1,
    High = 2,
    Critical = 3
}

/// <summary>
/// Status of a task
/// </summary>
public enum TaskStatus
{
    Pending,
    Assigned,
    Running,
    Completed,
    Failed,
    Cancelled,
    Timeout
}

/// <summary>
/// Result status of an operation
/// </summary>
public enum ResultStatus
{
    Success,
    PartialSuccess,
    Failed,
    Cancelled,
    Timeout
}

/// <summary>
/// Current status information about an agent
/// </summary>
public class AgentStatus
{
    public string AgentId { get; set; } = string.Empty;
    public string AgentName { get; set; } = string.Empty;
    public AgentType Type { get; set; }
    public AgentState State { get; set; }
    public int QueuedTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int FailedTasks { get; set; }
    public DateTime LastActivityTime { get; set; }
    public Dictionary<string, object> Metrics { get; set; } = new();
}
