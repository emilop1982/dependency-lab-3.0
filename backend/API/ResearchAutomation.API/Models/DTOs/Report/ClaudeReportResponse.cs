namespace ResearchAutomation.API.Models.DTOs.Report;

/// <summary>
/// Response with generated report using Claude AI
/// </summary>
public class ClaudeReportResponse
{
    /// <summary>
    /// Report ID
    /// </summary>
    public string ReportId { get; set; } = string.Empty;

    /// <summary>
    /// Report title
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Report topic
    /// </summary>
    public string Topic { get; set; } = string.Empty;

    /// <summary>
    /// Report type
    /// </summary>
    public string ReportType { get; set; } = string.Empty;

    /// <summary>
    /// Generated report content (markdown or HTML)
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Report sections
    /// </summary>
    public ReportSection[] Sections { get; set; } = Array.Empty<ReportSection>();

    /// <summary>
    /// Generated visualizations
    /// </summary>
    public ReportVisualization[] Visualizations { get; set; } = Array.Empty<ReportVisualization>();

    /// <summary>
    /// Statistical tables included
    /// </summary>
    public ReportTable[] Tables { get; set; } = Array.Empty<ReportTable>();

    /// <summary>
    /// Key findings summary
    /// </summary>
    public string[] KeyFindings { get; set; } = Array.Empty<string>();

    /// <summary>
    /// Recommendations
    /// </summary>
    public string[] Recommendations { get; set; } = Array.Empty<string>();

    /// <summary>
    /// References cited
    /// </summary>
    public ReportReference[] References { get; set; } = Array.Empty<ReportReference>();

    /// <summary>
    /// Metadata about the report generation
    /// </summary>
    public ReportMetadata Metadata { get; set; } = new();

    /// <summary>
    /// Output file paths
    /// </summary>
    public ReportOutputFiles Files { get; set; } = new();

    /// <summary>
    /// Time taken to generate
    /// </summary>
    public TimeSpan Duration { get; set; }

    /// <summary>
    /// Success message
    /// </summary>
    public string Message { get; set; } = string.Empty;
}

/// <summary>
/// A section of the generated report
/// </summary>
public class ReportSection
{
    /// <summary>
    /// Section title
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Section level (1 = main section, 2 = subsection, etc.)
    /// </summary>
    public int Level { get; set; } = 1;

    /// <summary>
    /// Section content (markdown)
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Order in the report
    /// </summary>
    public int Order { get; set; }
}

/// <summary>
/// Visualization included in the report
/// </summary>
public class ReportVisualization
{
    /// <summary>
    /// Visualization title
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Visualization type
    /// </summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// File path to visualization image
    /// </summary>
    public string FilePath { get; set; } = string.Empty;

    /// <summary>
    /// Caption or description
    /// </summary>
    public string? Caption { get; set; }

    /// <summary>
    /// Order in the report
    /// </summary>
    public int Order { get; set; }
}

/// <summary>
/// Statistical table in the report
/// </summary>
public class ReportTable
{
    /// <summary>
    /// Table title
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Table caption
    /// </summary>
    public string? Caption { get; set; }

    /// <summary>
    /// Column headers
    /// </summary>
    public string[] Headers { get; set; } = Array.Empty<string>();

    /// <summary>
    /// Table rows
    /// </summary>
    public string[][] Rows { get; set; } = Array.Empty<string[]>();

    /// <summary>
    /// Order in the report
    /// </summary>
    public int Order { get; set; }
}

/// <summary>
/// Reference citation
/// </summary>
public class ReportReference
{
    /// <summary>
    /// Citation ID
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Formatted citation text
    /// </summary>
    public string Citation { get; set; } = string.Empty;

    /// <summary>
    /// Reference type (article, book, website, etc.)
    /// </summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// URL if available
    /// </summary>
    public string? Url { get; set; }
}

/// <summary>
/// Report generation metadata
/// </summary>
public class ReportMetadata
{
    /// <summary>
    /// Generation timestamp
    /// </summary>
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Claude model used
    /// </summary>
    public string ClaudeModel { get; set; } = string.Empty;

    /// <summary>
    /// Total tokens used
    /// </summary>
    public int TotalTokens { get; set; }

    /// <summary>
    /// Number of Claude API calls made
    /// </summary>
    public int ApiCalls { get; set; }

    /// <summary>
    /// Word count
    /// </summary>
    public int WordCount { get; set; }

    /// <summary>
    /// Page count (estimated)
    /// </summary>
    public int EstimatedPages { get; set; }

    /// <summary>
    /// Data sources used
    /// </summary>
    public string[] DataSourcesUsed { get; set; } = Array.Empty<string>();
}

/// <summary>
/// Output file paths for the report
/// </summary>
public class ReportOutputFiles
{
    /// <summary>
    /// Markdown file path
    /// </summary>
    public string? MarkdownPath { get; set; }

    /// <summary>
    /// HTML file path
    /// </summary>
    public string? HtmlPath { get; set; }

    /// <summary>
    /// PDF file path
    /// </summary>
    public string? PdfPath { get; set; }

    /// <summary>
    /// DOCX file path
    /// </summary>
    public string? DocxPath { get; set; }

    /// <summary>
    /// LaTeX file path
    /// </summary>
    public string? LatexPath { get; set; }

    /// <summary>
    /// Supporting files directory
    /// </summary>
    public string? SupportingFilesDirectory { get; set; }
}
