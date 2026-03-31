using ResearchAutomation.Agents.Core.Agents.Base;
using ResearchAutomation.Agents.Models.Frontend;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.Json;

namespace ResearchAutomation.Agents.Core.Agents.ReportingAgents;

/// <summary>
/// Agent that generates interactive charts from JSON configuration
/// Supports Plotly.js, Chart.js, and other visualization libraries
/// </summary>
public class ChartGeneratorAgent : BaseAgent
{
    public override AgentType Type => AgentType.ChartGenerator;

    public override IReadOnlyList<AgentCapability> Capabilities =>
        new List<AgentCapability> { AgentCapability.GenerateCharts };

    public ChartGeneratorAgent(ILogger logger)
        : base(logger, "ChartGenerator")
    {
    }

    protected override async Task<AgentResult> ExecuteTaskAsync(AgentTask task, CancellationToken cancellationToken)
    {
        var startTime = DateTime.UtcNow;

        try
        {
            _logger.LogInformation($"📊 ChartGeneratorAgent starting chart generation");

            var config = GetParameter<ChartConfiguration>(task, "chartConfig");
            if (config == null)
            {
                return AgentResult.Failure(
                    task.TaskId,
                    AgentId,
                    "Chart configuration not provided");
            }

            // Generate chart code based on library
            string chartCode = config.Library switch
            {
                ChartLibrary.Plotly => GeneratePlotlyChart(config),
                ChartLibrary.ChartJs => GenerateChartJsChart(config),
                ChartLibrary.ApexCharts => GenerateApexChart(config),
                _ => throw new NotSupportedException($"Chart library {config.Library} not supported")
            };

            // Generate HTML wrapper
            string htmlOutput = GenerateHtmlWrapper(config, chartCode);

            // Save output if requested
            string? outputPath = GetParameter<string>(task, "outputPath");
            if (!string.IsNullOrEmpty(outputPath))
            {
                await File.WriteAllTextAsync(outputPath, htmlOutput);
                _logger.LogInformation($"✅ Chart saved to {outputPath}");
            }

            var result = AgentResult.Success(task.TaskId, AgentId)
                .WithData("chartCode", chartCode)
                .WithData("htmlOutput", htmlOutput)
                .WithData("chartId", config.ChartId)
                .WithData("chartType", config.ChartType.ToString())
                .WithData("seriesCount", config.Data.Series.Count)
                .WithData("generationTimeMs", (DateTime.UtcNow - startTime).TotalMilliseconds);

            _logger.LogInformation($"✅ Chart generated successfully: {config.ChartType}");

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error generating chart");
            return AgentResult.Failure(task.TaskId, AgentId, ex.Message);
        }
    }

    private string GeneratePlotlyChart(ChartConfiguration config)
    {
        var sb = new StringBuilder();

        sb.AppendLine($"var data_{config.ChartId} = [");

        foreach (var series in config.Data.Series)
        {
            sb.AppendLine("  {");

            // Type based on chart type
            var plotlyType = config.ChartType switch
            {
                ChartType.Line => "scatter",
                ChartType.Bar => "bar",
                ChartType.Scatter => "scatter",
                ChartType.Area => "scatter",
                ChartType.Pie => "pie",
                ChartType.Box => "box",
                ChartType.Heatmap => "heatmap",
                ChartType.Histogram => "histogram",
                _ => "scatter"
            };

            sb.AppendLine($"    type: '{plotlyType}',");
            sb.AppendLine($"    name: '{series.Name}',");

            if (config.ChartType != ChartType.Pie)
            {
                sb.AppendLine($"    x: {JsonSerializer.Serialize(config.Data.Categories ?? Enumerable.Range(0, series.Values.Count).Select(i => i.ToString()).ToList())},");
                sb.AppendLine($"    y: {JsonSerializer.Serialize(series.Values)},");

                if (config.ChartType == ChartType.Area)
                {
                    sb.AppendLine("    fill: 'tonexty',");
                }

                if (config.ChartType == ChartType.Line || config.ChartType == ChartType.Area)
                {
                    sb.AppendLine("    mode: 'lines+markers',");
                }
            }
            else
            {
                sb.AppendLine($"    labels: {JsonSerializer.Serialize(config.Data.Categories)},");
                sb.AppendLine($"    values: {JsonSerializer.Serialize(series.Values)},");
            }

            if (!string.IsNullOrEmpty(series.Color))
            {
                sb.AppendLine($"    marker: {{ color: '{series.Color}' }},");
            }

            sb.AppendLine("  },");
        }

        sb.AppendLine("];");
        sb.AppendLine();

        // Layout
        sb.AppendLine($"var layout_{config.ChartId} = {{");
        sb.AppendLine($"  title: '{config.Title}',");

        if (!string.IsNullOrEmpty(config.XAxisLabel))
        {
            sb.AppendLine($"  xaxis: {{ title: '{config.XAxisLabel}' }},");
        }

        if (!string.IsNullOrEmpty(config.YAxisLabel))
        {
            sb.AppendLine($"  yaxis: {{ title: '{config.YAxisLabel}' }},");
        }

        if (config.Responsive)
        {
            sb.AppendLine("  autosize: true,");
        }
        else
        {
            sb.AppendLine($"  width: {config.Width},");
            sb.AppendLine($"  height: {config.Height},");
        }

        sb.AppendLine($"  font: {{ family: '{config.Styling.FontFamily}' }},");
        sb.AppendLine($"  paper_bgcolor: '{config.Styling.BackgroundColor}',");
        sb.AppendLine($"  plot_bgcolor: '{config.Styling.BackgroundColor}',");

        if (config.Styling.Legend.Show)
        {
            sb.AppendLine($"  showlegend: true,");
            sb.AppendLine($"  legend: {{ orientation: '{config.Styling.Legend.Orientation}' }},");
        }

        sb.AppendLine("};");
        sb.AppendLine();

        // Config
        sb.AppendLine($"var config_{config.ChartId} = {{");
        sb.AppendLine($"  responsive: {config.Responsive.ToString().ToLower()},");
        sb.AppendLine("  displayModeBar: true,");

        if (config.ExportOptions.Enabled)
        {
            sb.AppendLine("  modeBarButtonsToAdd: ['downloadImage'],");
        }

        sb.AppendLine("};");
        sb.AppendLine();

        // Plot
        sb.AppendLine($"Plotly.newPlot('{config.ChartId}', data_{config.ChartId}, layout_{config.ChartId}, config_{config.ChartId});");

        return sb.ToString();
    }

    private string GenerateChartJsChart(ChartConfiguration config)
    {
        var sb = new StringBuilder();

        sb.AppendLine($"var ctx_{config.ChartId} = document.getElementById('{config.ChartId}').getContext('2d');");
        sb.AppendLine($"var chart_{config.ChartId} = new Chart(ctx_{config.ChartId}, {{");

        var chartType = config.ChartType switch
        {
            ChartType.Line => "line",
            ChartType.Bar => "bar",
            ChartType.Pie => "pie",
            ChartType.Donut => "doughnut",
            ChartType.Area => "line",
            ChartType.Radar => "radar",
            _ => "line"
        };

        sb.AppendLine($"  type: '{chartType}',");
        sb.AppendLine("  data: {");
        sb.AppendLine($"    labels: {JsonSerializer.Serialize(config.Data.Categories ?? new List<string>())},");
        sb.AppendLine("    datasets: [");

        for (int i = 0; i < config.Data.Series.Count; i++)
        {
            var series = config.Data.Series[i];
            var color = series.Color ?? config.Styling.ColorPalette[i % config.Styling.ColorPalette.Count];

            sb.AppendLine("      {");
            sb.AppendLine($"        label: '{series.Name}',");
            sb.AppendLine($"        data: {JsonSerializer.Serialize(series.Values)},");
            sb.AppendLine($"        backgroundColor: '{color}',");
            sb.AppendLine($"        borderColor: '{color}',");
            sb.AppendLine("        borderWidth: 2,");

            if (config.ChartType == ChartType.Area)
            {
                sb.AppendLine("        fill: true,");
            }

            sb.AppendLine($"      }}{(i < config.Data.Series.Count - 1 ? "," : "")}");
        }

        sb.AppendLine("    ]");
        sb.AppendLine("  },");
        sb.AppendLine("  options: {");
        sb.AppendLine($"    responsive: {config.Responsive.ToString().ToLower()},");
        sb.AppendLine("    plugins: {");
        sb.AppendLine("      legend: {");
        sb.AppendLine($"        display: {config.Styling.Legend.Show.ToString().ToLower()},");
        sb.AppendLine($"        position: '{config.Styling.Legend.Position}'");
        sb.AppendLine("      },");
        sb.AppendLine("      title: {");
        sb.AppendLine($"        display: true,");
        sb.AppendLine($"        text: '{config.Title}'");
        sb.AppendLine("      }");
        sb.AppendLine("    }");
        sb.AppendLine("  }");
        sb.AppendLine("});");

        return sb.ToString();
    }

    private string GenerateApexChart(ChartConfiguration config)
    {
        var options = new
        {
            chart = new
            {
                type = config.ChartType.ToString().ToLower(),
                height = config.Height,
                width = config.Width,
                animations = new { enabled = config.Interactivity.Animations }
            },
            series = config.Data.Series.Select(s => new
            {
                name = s.Name,
                data = s.Values
            }).ToList(),
            title = new { text = config.Title },
            xaxis = new
            {
                categories = config.Data.Categories,
                title = new { text = config.XAxisLabel }
            },
            yaxis = new
            {
                title = new { text = config.YAxisLabel }
            },
            colors = config.Styling.ColorPalette
        };

        var json = JsonSerializer.Serialize(options, new JsonSerializerOptions { WriteIndented = true });

        return $@"var options = {json};
var chart = new ApexCharts(document.querySelector('#{config.ChartId}'), options);
chart.render();";
    }

    private string GenerateHtmlWrapper(ChartConfiguration config, string chartCode)
    {
        var libraryScript = config.Library switch
        {
            ChartLibrary.Plotly => "<script src='https://cdn.plot.ly/plotly-2.26.0.min.js'></script>",
            ChartLibrary.ChartJs => "<script src='https://cdn.jsdelivr.net/npm/chart.js@4.4.0/dist/chart.umd.min.js'></script>",
            ChartLibrary.ApexCharts => "<script src='https://cdn.jsdelivr.net/npm/apexcharts@3.44.0/dist/apexcharts.min.js'></script>",
            _ => ""
        };

        var elementType = config.Library == ChartLibrary.ChartJs ? "canvas" : "div";

        return $@"<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>{config.Title}</title>
    {libraryScript}
    <style>
        body {{
            font-family: {config.Styling.FontFamily};
            margin: 20px;
            background-color: {config.Styling.BackgroundColor};
        }}
        #{config.ChartId} {{
            width: 100%;
            height: {config.Height}px;
        }}
    </style>
</head>
<body>
    <{elementType} id='{config.ChartId}'></{elementType}>
    <script>
        {chartCode}
    </script>
</body>
</html>";
    }
}
