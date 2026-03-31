using ResearchAutomation.Agents.Core.Agents.Base;
using ResearchAutomation.Agents.Models.Frontend;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.Json;

namespace ResearchAutomation.Agents.Core.Agents.ReportingAgents;

/// <summary>
/// Agent that builds interactive dashboards from JSON configuration
/// Combines charts, tables, cards, and other UI components
/// </summary>
public class DashboardBuilderAgent : BaseAgent
{
    public override AgentType Type => AgentType.DashboardBuilder;

    public override IReadOnlyList<AgentCapability> Capabilities =>
        new List<AgentCapability> { AgentCapability.BuildDashboard };

    private readonly ChartGeneratorAgent? _chartGenerator;
    private readonly TableGeneratorAgent? _tableGenerator;

    public DashboardBuilderAgent(
        ILogger logger,
        ChartGeneratorAgent? chartGenerator = null,
        TableGeneratorAgent? tableGenerator = null)
        : base(logger, "DashboardBuilder")
    {
        _chartGenerator = chartGenerator;
        _tableGenerator = tableGenerator;
    }

    protected override async Task<AgentResult> ExecuteTaskAsync(AgentTask task, CancellationToken cancellationToken)
    {
        var startTime = DateTime.UtcNow;

        try
        {
            _logger.LogInformation($"📊 DashboardBuilderAgent starting dashboard build");

            var config = GetParameter<DashboardConfiguration>(task, "dashboardConfig");
            if (config == null)
            {
                return AgentResult.Failure(
                    task.TaskId,
                    AgentId,
                    "Dashboard configuration not provided");
            }

            // Generate dashboard HTML
            var dashboardHtml = await GenerateDashboardHtml(config);

            // Save output if requested
            string? outputPath = GetParameter<string>(task, "outputPath");
            if (!string.IsNullOrEmpty(outputPath))
            {
                await File.WriteAllTextAsync(outputPath, dashboardHtml);
                _logger.LogInformation($"✅ Dashboard saved to {outputPath}");
            }

            var result = AgentResult.Success(task.TaskId, AgentId)
                .WithData("dashboardHtml", dashboardHtml)
                .WithData("dashboardId", config.DashboardId)
                .WithData("componentCount", config.Components.Count)
                .WithData("generationTimeMs", (DateTime.UtcNow - startTime).TotalMilliseconds);

            _logger.LogInformation($"✅ Dashboard generated successfully with {config.Components.Count} components");

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error generating dashboard");
            return AgentResult.Failure(task.TaskId, AgentId, ex.Message);
        }
    }

    private async Task<string> GenerateDashboardHtml(DashboardConfiguration config)
    {
        var sb = new StringBuilder();

        // HTML Header
        sb.AppendLine(GenerateHtmlHeader(config));

        // Body start
        sb.AppendLine("<body>");

        // Navigation/Header
        sb.AppendLine(GenerateDashboardHeader(config));

        // Filters section
        if (config.Interactivity.Filters.Any())
        {
            sb.AppendLine(GenerateFiltersSection(config));
        }

        // Main content
        sb.AppendLine("<div class='container-fluid'>");

        // Generate grid layout
        sb.AppendLine(await GenerateGridLayout(config));

        sb.AppendLine("</div>");

        // Footer
        sb.AppendLine(GenerateDashboardFooter(config));

        // Scripts
        sb.AppendLine(GenerateScripts(config));

        sb.AppendLine("</body>");
        sb.AppendLine("</html>");

        return sb.ToString();
    }

    private string GenerateHtmlHeader(DashboardConfiguration config)
    {
        return $@"<!DOCTYPE html>
<html lang='es'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>{config.Title}</title>
    <link href='https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css' rel='stylesheet'>
    <link href='https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.1/font/bootstrap-icons.css' rel='stylesheet'>
    <script src='https://cdn.plot.ly/plotly-2.26.0.min.js'></script>
    <script src='https://code.jquery.com/jquery-3.7.1.min.js'></script>
    <style>
        :root {{
            --primary-color: {config.Theme.PrimaryColor};
            --secondary-color: {config.Theme.SecondaryColor};
            --bg-color: {config.Theme.BackgroundColor};
            --text-color: {config.Theme.TextColor};
        }}
        body {{
            font-family: {config.Theme.FontFamily};
            background-color: var(--bg-color);
            color: var(--text-color);
        }}
        .dashboard-header {{
            background: linear-gradient(135deg, var(--primary-color) 0%, var(--secondary-color) 100%);
            color: white;
            padding: 20px;
            margin-bottom: 30px;
            border-radius: 0 0 16px 16px;
            box-shadow: 0 4px 12px rgba(0,0,0,0.15);
        }}
        .component-card {{
            background: white;
            border-radius: {config.Components.FirstOrDefault()?.Styling.BorderRadius ?? 8}px;
            padding: {config.Components.FirstOrDefault()?.Styling.Padding ?? 20}px;
            box-shadow: {config.Components.FirstOrDefault()?.Styling.Shadow ?? "0 2px 8px rgba(0,0,0,0.1)"};
            margin-bottom: 20px;
            height: 100%;
        }}
        .component-title {{
            font-size: 18px;
            font-weight: 600;
            margin-bottom: 15px;
            color: var(--primary-color);
        }}
        .metric-card {{
            text-align: center;
            padding: 30px;
        }}
        .metric-value {{
            font-size: 48px;
            font-weight: 700;
            background: linear-gradient(135deg, var(--primary-color), var(--secondary-color));
            -webkit-background-clip: text;
            -webkit-text-fill-color: transparent;
        }}
        .metric-label {{
            font-size: 16px;
            color: #6c757d;
            margin-top: 10px;
        }}
        .filters-section {{
            background: white;
            padding: 20px;
            margin-bottom: 30px;
            border-radius: 12px;
            box-shadow: 0 2px 8px rgba(0,0,0,0.1);
        }}
    </style>
</head>";
    }

    private string GenerateDashboardHeader(DashboardConfiguration config)
    {
        return $@"
    <div class='dashboard-header'>
        <div class='container-fluid'>
            <h1 class='mb-2'>{config.Title}</h1>
            {(!string.IsNullOrEmpty(config.Description) ? $"<p class='mb-0 opacity-90'>{config.Description}</p>" : "")}
        </div>
    </div>";
    }

    private string GenerateFiltersSection(DashboardConfiguration config)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<div class='container-fluid'>");
        sb.AppendLine("  <div class='filters-section'>");
        sb.AppendLine("    <div class='row g-3'>");

        foreach (var filter in config.Interactivity.Filters)
        {
            sb.AppendLine($"    <div class='col-md-{12 / Math.Min(config.Interactivity.Filters.Count, 4)}'>");
            sb.AppendLine($"      <label class='form-label'>{filter.Label}</label>");

            switch (filter.Type)
            {
                case FilterType.Dropdown:
                    sb.AppendLine($"      <select class='form-select' id='{filter.FilterId}' data-field='{filter.Field}'>");
                    foreach (var option in filter.Options ?? new List<string>())
                    {
                        sb.AppendLine($"        <option value='{option}'>{option}</option>");
                    }
                    sb.AppendLine("      </select>");
                    break;

                case FilterType.DateRange:
                    sb.AppendLine($"      <input type='date' class='form-control' id='{filter.FilterId}' data-field='{filter.Field}'>");
                    break;

                case FilterType.Search:
                    sb.AppendLine($"      <input type='text' class='form-control' placeholder='Buscar...' id='{filter.FilterId}' data-field='{filter.Field}'>");
                    break;

                case FilterType.Toggle:
                    sb.AppendLine($"      <div class='form-check form-switch'>");
                    sb.AppendLine($"        <input class='form-check-input' type='checkbox' id='{filter.FilterId}' data-field='{filter.Field}'>");
                    sb.AppendLine($"      </div>");
                    break;
            }

            sb.AppendLine("    </div>");
        }

        sb.AppendLine("  </div>");
        sb.AppendLine("  </div>");
        sb.AppendLine("</div>");

        return sb.ToString();
    }

    private async Task<string> GenerateGridLayout(DashboardConfiguration config)
    {
        var sb = new StringBuilder();

        // Group components by row
        var componentsByRow = config.Components
            .OrderBy(c => c.Position.Row)
            .ThenBy(c => c.Position.Col)
            .GroupBy(c => c.Position.Row);

        foreach (var row in componentsByRow)
        {
            sb.AppendLine("<div class='row g-3 mb-3'>");

            foreach (var component in row)
            {
                if (!component.Visibility.Visible) continue;

                var colWidth = Math.Max(1, Math.Min(12, component.Position.Width * (12 / config.Layout.Columns)));
                sb.AppendLine($"  <div class='col-md-{colWidth}'>");
                sb.AppendLine("    <div class='component-card'>");

                if (!string.IsNullOrEmpty(component.Title))
                {
                    sb.AppendLine($"      <div class='component-title'>{component.Title}</div>");
                }

                // Generate component content based on type
                sb.AppendLine(await GenerateComponentContent(component));

                sb.AppendLine("    </div>");
                sb.AppendLine("  </div>");
            }

            sb.AppendLine("</div>");
        }

        return sb.ToString();
    }

    private async Task<string> GenerateComponentContent(DashboardComponent component)
    {
        return component.Type switch
        {
            ComponentType.Chart => GenerateChartComponent(component),
            ComponentType.Table => GenerateTableComponent(component),
            ComponentType.Card => GenerateCardComponent(component),
            ComponentType.Metric => GenerateMetricComponent(component),
            ComponentType.Text => GenerateTextComponent(component),
            ComponentType.CustomHtml => component.Configuration?.ToString() ?? "",
            _ => $"<p>Component type {component.Type} not implemented</p>"
        };
    }

    private string GenerateChartComponent(DashboardComponent component)
    {
        return $"<div id='{component.ComponentId}' style='height: 400px;'></div>";
    }

    private string GenerateTableComponent(DashboardComponent component)
    {
        return $"<div id='{component.ComponentId}'></div>";
    }

    private string GenerateCardComponent(DashboardComponent component)
    {
        return $"<div id='{component.ComponentId}' class='card-content'>{component.Configuration}</div>";
    }

    private string GenerateMetricComponent(DashboardComponent component)
    {
        var config = JsonSerializer.Deserialize<Dictionary<string, object>>(
            component.Configuration?.ToString() ?? "{}");

        var value = config?.GetValueOrDefault("value", "0")?.ToString() ?? "0";
        var label = config?.GetValueOrDefault("label", "Metric")?.ToString() ?? "Metric";
        var icon = config?.GetValueOrDefault("icon", "bi-graph-up")?.ToString() ?? "bi-graph-up";

        return $@"
        <div class='metric-card'>
            <i class='bi {icon}' style='font-size: 48px; color: var(--primary-color);'></i>
            <div class='metric-value'>{value}</div>
            <div class='metric-label'>{label}</div>
        </div>";
    }

    private string GenerateTextComponent(DashboardComponent component)
    {
        return $"<div class='text-content'>{component.Configuration}</div>";
    }

    private string GenerateDashboardFooter(DashboardConfiguration config)
    {
        return $@"
    <footer class='text-center mt-5 mb-3 text-muted'>
        <small>Generated by Research Automation Framework | {DateTime.Now:yyyy-MM-dd HH:mm}</small>
    </footer>";
    }

    private string GenerateScripts(DashboardConfiguration config)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<script>");
        sb.AppendLine("$(document).ready(function() {");

        // Refresh interval if configured
        if (config.RefreshInterval.HasValue && config.RefreshInterval > 0)
        {
            sb.AppendLine($"  setInterval(function() {{");
            sb.AppendLine($"    console.log('Refreshing dashboard...');");
            sb.AppendLine($"    // Implement refresh logic");
            sb.AppendLine($"  }}, {config.RefreshInterval * 1000});");
        }

        // Filter change handlers
        if (config.Interactivity.Filters.Any())
        {
            sb.AppendLine("  $('.form-select, .form-control, .form-check-input').on('change keyup', function() {");
            sb.AppendLine("    console.log('Filter changed:', $(this).data('field'), $(this).val());");
            sb.AppendLine("    // Implement filter logic");
            sb.AppendLine("  });");
        }

        sb.AppendLine("});");
        sb.AppendLine("</script>");

        return sb.ToString();
    }
}
