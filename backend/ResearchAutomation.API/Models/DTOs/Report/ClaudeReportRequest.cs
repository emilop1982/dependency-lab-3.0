using System.ComponentModel.DataAnnotations;

namespace ResearchAutomation.API.Models.DTOs.Report;

/// <summary>
/// Request to generate a research report using Claude AI
/// </summary>
public class ClaudeReportRequest
{
    /// <summary>
    /// Report topic or research question
    /// </summary>
    [Required]
    [MinLength(10, ErrorMessage = "Topic must be at least 10 characters")]
    public string Topic { get; set; } = string.Empty;

    /// <summary>
    /// Report type
    /// </summary>
    public ReportType ReportType { get; set; } = ReportType.ResearchPaper;

    /// <summary>
    /// Data sources to include in the report
    /// </summary>
    public ReportDataSource[] DataSources { get; set; } = Array.Empty<ReportDataSource>();

    /// <summary>
    /// Network analysis results to include (optional)
    /// </summary>
    public string? NetworkId { get; set; }

    /// <summary>
    /// Econometric model results to include (optional)
    /// </summary>
    public string[]? ModelIds { get; set; }

    /// <summary>
    /// Descriptive statistics analysis IDs to include (optional)
    /// </summary>
    public string[]? DescriptiveStatsIds { get; set; }

    /// <summary>
    /// Correlation analysis IDs to include (optional)
    /// </summary>
    public string[]? CorrelationAnalysisIds { get; set; }

    /// <summary>
    /// Additional context or instructions for Claude
    /// </summary>
    public string? AdditionalContext { get; set; }

    /// <summary>
    /// Target audience level
    /// </summary>
    public AudienceLevel AudienceLevel { get; set; } = AudienceLevel.Academic;

    /// <summary>
    /// Desired report length
    /// </summary>
    public ReportLength Length { get; set; } = ReportLength.Standard;

    /// <summary>
    /// Whether to include visualizations
    /// </summary>
    public bool IncludeVisualizations { get; set; } = true;

    /// <summary>
    /// Whether to include statistical tables
    /// </summary>
    public bool IncludeTables { get; set; } = true;

    /// <summary>
    /// Whether to include literature review
    /// </summary>
    public bool IncludeLiteratureReview { get; set; } = false;

    /// <summary>
    /// Literature categories to filter by (optional, if empty searches all categories)
    /// </summary>
    public string[]? LiteratureCategories { get; set; }

    /// <summary>
    /// Citation style
    /// </summary>
    public CitationStyle CitationStyle { get; set; } = CitationStyle.APA;

    /// <summary>
    /// Output directory for report
    /// </summary>
    public string? OutputDirectory { get; set; }

    /// <summary>
    /// Output format
    /// </summary>
    public ReportFormat OutputFormat { get; set; } = ReportFormat.Markdown;
}

/// <summary>
/// Data source reference for report generation
/// </summary>
public class ReportDataSource
{
    /// <summary>
    /// Data source type
    /// </summary>
    public DataSourceType Type { get; set; }

    /// <summary>
    /// File path or data identifier
    /// </summary>
    public string Source { get; set; } = string.Empty;

    /// <summary>
    /// Description of the data
    /// </summary>
    public string? Description { get; set; }
}

/// <summary>
/// Type of report to generate
/// </summary>
public enum ReportType
{
    /// <summary>
    /// Full research paper with methodology and results
    /// </summary>
    ResearchPaper,

    /// <summary>
    /// Executive summary for decision-makers
    /// </summary>
    ExecutiveSummary,

    /// <summary>
    /// Technical documentation
    /// </summary>
    TechnicalReport,

    /// <summary>
    /// Policy brief for policymakers
    /// </summary>
    PolicyBrief,

    /// <summary>
    /// Data analysis report
    /// </summary>
    DataAnalysis
}

/// <summary>
/// Data source types
/// </summary>
public enum DataSourceType
{
    /// <summary>
    /// BACI trade data
    /// </summary>
    BACI,

    /// <summary>
    /// Network analysis results
    /// </summary>
    NetworkAnalysis,

    /// <summary>
    /// Econometric model results
    /// </summary>
    EconometricModel,

    /// <summary>
    /// Custom CSV data
    /// </summary>
    CSV,

    /// <summary>
    /// External API or database
    /// </summary>
    External
}

/// <summary>
/// Target audience level
/// </summary>
public enum AudienceLevel
{
    /// <summary>
    /// General public
    /// </summary>
    General,

    /// <summary>
    /// Business professionals
    /// </summary>
    Professional,

    /// <summary>
    /// Academic researchers
    /// </summary>
    Academic,

    /// <summary>
    /// Technical experts
    /// </summary>
    Technical
}

/// <summary>
/// Report length preference
/// </summary>
public enum ReportLength
{
    /// <summary>
    /// Brief summary (1-2 pages)
    /// </summary>
    Brief,

    /// <summary>
    /// Standard report (5-10 pages)
    /// </summary>
    Standard,

    /// <summary>
    /// Comprehensive report (15-30 pages)
    /// </summary>
    Comprehensive,

    /// <summary>
    /// Extended research paper (30+ pages)
    /// </summary>
    Extended
}

/// <summary>
/// Citation style
/// </summary>
public enum CitationStyle
{
    /// <summary>
    /// APA 7th edition
    /// </summary>
    APA,

    /// <summary>
    /// Chicago style
    /// </summary>
    Chicago,

    /// <summary>
    /// MLA style
    /// </summary>
    MLA,

    /// <summary>
    /// Harvard style
    /// </summary>
    Harvard,

    /// <summary>
    /// IEEE style
    /// </summary>
    IEEE
}

/// <summary>
/// Report output format
/// </summary>
public enum ReportFormat
{
    /// <summary>
    /// Markdown format
    /// </summary>
    Markdown,

    /// <summary>
    /// HTML format
    /// </summary>
    HTML,

    /// <summary>
    /// PDF format
    /// </summary>
    PDF,

    /// <summary>
    /// Microsoft Word (DOCX)
    /// </summary>
    DOCX,

    /// <summary>
    /// LaTeX format
    /// </summary>
    LaTeX
}
