using ResearchAutomation.Agents.Core.Agents.Base;
using ResearchAutomation.Agents.Models.Frontend;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.Json;

namespace ResearchAutomation.Agents.Core.Agents.ReportingAgents;

/// <summary>
/// Agent that generates comprehensive HTML reports from JSON configuration
/// Combines narrative, charts, tables, and other components
/// </summary>
public class HTMLReportAgent : BaseAgent
{
    public override AgentType Type => AgentType.HTMLReportGenerator;

    public override IReadOnlyList<AgentCapability> Capabilities =>
        new List<AgentCapability> { AgentCapability.CompileReport };

    private readonly ChartGeneratorAgent? _chartGenerator;
    private readonly TableGeneratorAgent? _tableGenerator;

    public HTMLReportAgent(
        ILogger logger,
        ChartGeneratorAgent? chartGenerator = null,
        TableGeneratorAgent? tableGenerator = null)
        : base(logger, "HTMLReport")
    {
        _chartGenerator = chartGenerator;
        _tableGenerator = tableGenerator;
    }

    protected override async Task<AgentResult> ExecuteTaskAsync(AgentTask task, CancellationToken cancellationToken)
    {
        var startTime = DateTime.UtcNow;

        try
        {
            _logger.LogInformation($"📄 HTMLReportAgent starting report generation");

            var config = GetParameter<ReportConfiguration>(task, "reportConfig");
            if (config == null)
            {
                return AgentResult.Failure(
                    task.TaskId,
                    AgentId,
                    "Report configuration not provided");
            }

            // Generate report HTML
            var reportHtml = await GenerateReportHtml(config);

            // Save output
            string? outputPath = GetParameter<string>(task, "outputPath");
            if (!string.IsNullOrEmpty(outputPath))
            {
                await File.WriteAllTextAsync(outputPath, reportHtml);
                _logger.LogInformation($"✅ Report saved to {outputPath}");
            }

            var result = AgentResult.Success(task.TaskId, AgentId)
                .WithData("reportHtml", reportHtml)
                .WithData("reportId", config.ReportId)
                .WithData("sectionCount", config.Sections.Count)
                .WithData("pageCount", EstimatePageCount(reportHtml))
                .WithData("generationTimeMs", (DateTime.UtcNow - startTime).TotalMilliseconds);

            _logger.LogInformation($"✅ Report generated successfully: {config.Sections.Count} sections");

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error generating report");
            return AgentResult.Failure(task.TaskId, AgentId, ex.Message);
        }
    }

    private async Task<string> GenerateReportHtml(ReportConfiguration config)
    {
        var sb = new StringBuilder();

        // HTML Header
        sb.AppendLine(GenerateHtmlHeader(config));

        sb.AppendLine("<body>");

        // Cover page
        sb.AppendLine(GenerateCoverPage(config));

        // Table of contents
        if (config.Export.IncludeTableOfContents)
        {
            sb.AppendLine(GenerateTableOfContents(config));
        }

        // Executive summary
        if (config.Export.IncludeExecutiveSummary)
        {
            sb.AppendLine(GenerateExecutiveSummary(config));
        }

        // Main content sections
        sb.AppendLine("<div class='container'>");

        foreach (var section in config.Sections.OrderBy(s => s.Order).Where(s => s.Visible))
        {
            sb.AppendLine(await GenerateSection(section, config));
        }

        sb.AppendLine("</div>");

        // Appendix
        if (config.Export.IncludeAppendix)
        {
            sb.AppendLine(GenerateAppendix(config));
        }

        // Footer
        sb.AppendLine(GenerateReportFooter(config));

        sb.AppendLine("</body>");
        sb.AppendLine("</html>");

        return sb.ToString();
    }

    private string GenerateHtmlHeader(ReportConfiguration config)
    {
        return $@"<!DOCTYPE html>
<html lang='es'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <meta name='author' content='{string.Join(", ", config.Authors)}'>
    <meta name='description' content='{config.Subtitle}'>
    <title>{config.Title}</title>
    <link href='https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css' rel='stylesheet'>
    <link href='https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.1/font/bootstrap-icons.css' rel='stylesheet'>
    <link href='https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&display=swap' rel='stylesheet'>
    <script src='https://cdn.plot.ly/plotly-2.26.0.min.js'></script>
    <script src='https://cdn.jsdelivr.net/npm/marked/marked.min.js'></script>
    <script src='https://polyfill.io/v3/polyfill.min.js?features=es6'></script>
    <script id='MathJax-script' async src='https://cdn.jsdelivr.net/npm/mathjax@3/es5/tex-mml-chtml.js'></script>
    <style>
        @page {{
            size: {config.Styling.Layout.PageSize};
            margin: {config.Styling.Layout.Margins.Top}mm {config.Styling.Layout.Margins.Right}mm
                    {config.Styling.Layout.Margins.Bottom}mm {config.Styling.Layout.Margins.Left}mm;
        }}

        :root {{
            --primary-color: {config.Styling.Theme.PrimaryColor};
            --secondary-color: {config.Styling.Theme.SecondaryColor};
            --accent-color: {config.Styling.Theme.AccentColor};
            --text-color: {config.Styling.Theme.TextColor};
            --border-color: {config.Styling.Theme.BorderColor};
        }}

        * {{
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }}

        body {{
            font-family: {config.Styling.Typography.FontFamily};
            font-size: {config.Styling.Typography.BaseFontSize}px;
            line-height: {config.Styling.Typography.LineHeight};
            color: var(--text-color);
            background-color: {config.Styling.Theme.BackgroundColor};
        }}

        .cover-page {{
            min-height: 100vh;
            display: flex;
            flex-direction: column;
            justify-content: center;
            align-items: center;
            background: linear-gradient(135deg, var(--primary-color) 0%, var(--secondary-color) 100%);
            color: white;
            text-align: center;
            padding: 60px 40px;
            page-break-after: always;
        }}

        .cover-title {{
            font-size: 64px;
            font-weight: 700;
            margin-bottom: 20px;
            text-shadow: 2px 2px 4px rgba(0,0,0,0.2);
        }}

        .cover-subtitle {{
            font-size: 28px;
            font-weight: 400;
            margin-bottom: 40px;
            opacity: 0.9;
        }}

        .cover-authors {{
            font-size: 20px;
            margin-bottom: 20px;
        }}

        .cover-date {{
            font-size: 18px;
            opacity: 0.8;
        }}

        .toc {{
            page-break-after: always;
            padding: 40px;
        }}

        .toc-title {{
            font-size: 36px;
            font-weight: 700;
            margin-bottom: 30px;
            color: var(--primary-color);
        }}

        .toc-item {{
            padding: 10px 0;
            border-bottom: 1px dotted var(--border-color);
            display: flex;
            justify-content: space-between;
        }}

        .toc-item-title {{
            font-weight: 500;
        }}

        .container {{
            max-width: 1200px;
            margin: 0 auto;
            padding: 40px 20px;
        }}

        .section {{
            margin-bottom: 60px;
            page-break-inside: avoid;
        }}

        .section-title {{
            font-size: 32px;
            font-weight: 700;
            margin-bottom: 20px;
            color: var(--primary-color);
            border-bottom: 3px solid var(--accent-color);
            padding-bottom: 10px;
        }}

        .section-title.level-1 {{ font-size: 32px; }}
        .section-title.level-2 {{ font-size: 28px; margin-left: 20px; }}
        .section-title.level-3 {{ font-size: 24px; margin-left: 40px; }}

        .content-block {{
            background: white;
            padding: 30px;
            margin-bottom: 30px;
            border-radius: 12px;
            box-shadow: 0 2px 8px rgba(0,0,0,0.1);
        }}

        .content-title {{
            font-size: 20px;
            font-weight: 600;
            margin-bottom: 15px;
            color: var(--secondary-color);
        }}

        .text-content {{
            text-align: justify;
            margin-bottom: 20px;
        }}

        .text-content p {{
            margin-bottom: 15px;
        }}

        .alert {{
            padding: 20px;
            border-radius: 8px;
            margin-bottom: 20px;
        }}

        .alert-info {{ background: #e3f2fd; border-left: 4px solid #2196f3; }}
        .alert-warning {{ background: #fff3e0; border-left: 4px solid #ff9800; }}
        .alert-success {{ background: #e8f5e9; border-left: 4px solid #4caf50; }}
        .alert-danger {{ background: #ffebee; border-left: 4px solid #f44336; }}

        .quote {{
            border-left: 4px solid var(--accent-color);
            padding-left: 20px;
            margin: 20px 0;
            font-style: italic;
            color: #666;
        }}

        code {{
            font-family: {config.Styling.Typography.CodeFont};
            background: #f5f5f5;
            padding: 2px 6px;
            border-radius: 4px;
            font-size: 14px;
        }}

        pre {{
            background: #f5f5f5;
            padding: 20px;
            border-radius: 8px;
            overflow-x: auto;
        }}

        .report-footer {{
            background: linear-gradient(135deg, var(--primary-color) 0%, var(--secondary-color) 100%);
            color: white;
            text-align: center;
            padding: 40px;
            margin-top: 60px;
        }}

        .watermark {{
            position: fixed;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%) rotate(-45deg);
            font-size: 120px;
            opacity: 0.05;
            pointer-events: none;
            font-weight: 700;
        }}

        @media print {{
            .section {{
                page-break-inside: avoid;
            }}
            .content-block {{
                box-shadow: none;
                border: 1px solid var(--border-color);
            }}
        }}

        {config.Styling.CustomCss}
    </style>
</head>";
    }

    private string GenerateCoverPage(ReportConfiguration config)
    {
        return $@"
    <div class='cover-page'>
        <div>
            <div class='cover-title'>{config.Title}</div>
            {(!string.IsNullOrEmpty(config.Subtitle) ? $"<div class='cover-subtitle'>{config.Subtitle}</div>" : "")}
            <div class='cover-authors'>{string.Join(" • ", config.Authors)}</div>
            <div class='cover-date'>{config.Date:MMMM yyyy}</div>
            <div class='mt-4 small'>
                <span class='badge bg-light text-dark'>{config.Metadata.Confidentiality}</span>
                <span class='badge bg-light text-dark'>v{config.Metadata.Version}</span>
            </div>
        </div>
    </div>
    {(!string.IsNullOrEmpty(config.Export.Watermark) ? $"<div class='watermark'>{config.Export.Watermark}</div>" : "")}";
    }

    private string GenerateTableOfContents(ReportConfiguration config)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<div class='toc'>");
        sb.AppendLine("  <div class='toc-title'>Tabla de Contenidos</div>");

        int pageNumber = 1;
        foreach (var section in config.Sections.OrderBy(s => s.Order).Where(s => s.Visible))
        {
            var indent = section.Level > 1 ? $"style='margin-left: {(section.Level - 1) * 20}px;'" : "";
            sb.AppendLine($"  <div class='toc-item' {indent}>");
            sb.AppendLine($"    <span class='toc-item-title'>{section.Title}</span>");
            sb.AppendLine($"    <span class='toc-page'>{pageNumber}</span>");
            sb.AppendLine("  </div>");
            pageNumber += section.Content.Count;
        }

        sb.AppendLine("</div>");
        return sb.ToString();
    }

    private string GenerateExecutiveSummary(ReportConfiguration config)
    {
        return @"
    <div class='container'>
        <div class='section'>
            <h1 class='section-title'>Resumen Ejecutivo</h1>
            <div class='content-block'>
                <p>Este informe presenta un análisis comprehensivo de los datos y resultados obtenidos.</p>
                <p>Los hallazgos principales se detallan en las secciones siguientes.</p>
            </div>
        </div>
    </div>";
    }

    private async Task<string> GenerateSection(ReportSection section, ReportConfiguration config)
    {
        var sb = new StringBuilder();

        sb.AppendLine($"<div class='section' id='section-{section.SectionId}'>");
        sb.AppendLine($"  <h{section.Level} class='section-title level-{section.Level}'>{section.Title}</h{section.Level}>");

        foreach (var content in section.Content.OrderBy(c => c.Order))
        {
            sb.AppendLine(await GenerateContent(content));
        }

        sb.AppendLine("</div>");

        return sb.ToString();
    }

    private async Task<string> GenerateContent(ReportContent content)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<div class='content-block'>");

        if (!string.IsNullOrEmpty(content.Title))
        {
            sb.AppendLine($"  <div class='content-title'>{content.Title}</div>");
        }

        var contentHtml = content.Type switch
        {
            ContentType.Text => $"<div class='text-content'>{content.Data}</div>",
            ContentType.Markdown => $"<div class='text-content markdown-content'><script>document.currentScript.parentElement.innerHTML = marked.parse(`{content.Data}`);</script></div>",
            ContentType.Chart => $"<div id='chart-{content.ContentId}' style='height: 400px;'></div>",
            ContentType.Table => GenerateTableContent(content),
            ContentType.Alert => $"<div class='alert alert-{GetAlertType(content)}'>{content.Data}</div>",
            ContentType.Quote => $"<div class='quote'>{content.Data}</div>",
            ContentType.Code => $"<pre><code>{content.Data}</code></pre>",
            ContentType.Formula => $"<div class='formula'>\\[{content.Data}\\]</div>",
            ContentType.Divider => "<hr>",
            ContentType.KeyValue => GenerateKeyValueContent(content),
            ContentType.Metric => GenerateMetricContent(content),
            _ => content.Data?.ToString() ?? ""
        };

        sb.AppendLine(contentHtml);
        sb.AppendLine("</div>");

        return sb.ToString();
    }

    private string GenerateTableContent(ReportContent content)
    {
        return $"<div id='table-{content.ContentId}'></div>";
    }

    private string GenerateKeyValueContent(ReportContent content)
    {
        var data = JsonSerializer.Deserialize<Dictionary<string, string>>(
            content.Data?.ToString() ?? "{}");

        var sb = new StringBuilder();
        sb.AppendLine("<div class='row'>");

        foreach (var (key, value) in data ?? new Dictionary<string, string>())
        {
            sb.AppendLine($"  <div class='col-md-6 mb-3'>");
            sb.AppendLine($"    <strong>{key}:</strong> {value}");
            sb.AppendLine($"  </div>");
        }

        sb.AppendLine("</div>");
        return sb.ToString();
    }

    private string GenerateMetricContent(ReportContent content)
    {
        var config = JsonSerializer.Deserialize<Dictionary<string, object>>(
            content.Data?.ToString() ?? "{}");

        var value = config?.GetValueOrDefault("value", "0")?.ToString() ?? "0";
        var label = config?.GetValueOrDefault("label", "")?.ToString() ?? "";

        return $@"
        <div class='text-center'>
            <div style='font-size: 48px; font-weight: 700; color: var(--primary-color);'>{value}</div>
            <div style='color: #6c757d;'>{label}</div>
        </div>";
    }

    private string GetAlertType(ReportContent content)
    {
        var config = JsonSerializer.Deserialize<Dictionary<string, object>>(
            content.Configuration?.ToString() ?? "{}");
        return config?.GetValueOrDefault("type", "info")?.ToString() ?? "info";
    }

    private string GenerateAppendix(ReportConfiguration config)
    {
        return @"
    <div class='container'>
        <div class='section'>
            <h1 class='section-title'>Apéndice</h1>
            <div class='content-block'>
                <p>Material complementario y referencias técnicas.</p>
            </div>
        </div>
    </div>";
    }

    private string GenerateReportFooter(ReportConfiguration config)
    {
        return $@"
    <div class='report-footer'>
        <div class='mb-3'>
            <strong>{config.Metadata.Organization ?? "Research Automation Framework"}</strong>
        </div>
        <div>
            {config.Title} | {config.Date:MMMM yyyy}
        </div>
        <div class='mt-3 small'>
            <span>Version {config.Metadata.Version}</span>
            {(config.Metadata.Tags.Any() ? $" | {string.Join(", ", config.Metadata.Tags)}" : "")}
        </div>
    </div>";
    }

    private int EstimatePageCount(string html)
    {
        // Rough estimation: ~2000 characters per page
        return Math.Max(1, html.Length / 2000);
    }
}
