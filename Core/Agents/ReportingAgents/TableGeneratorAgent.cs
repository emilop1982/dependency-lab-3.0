using ResearchAutomation.Agents.Core.Agents.Base;
using ResearchAutomation.Agents.Models.Frontend;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.Json;

namespace ResearchAutomation.Agents.Core.Agents.ReportingAgents;

/// <summary>
/// Agent that generates HTML tables from JSON configuration
/// Supports Bootstrap 5, DataTables, and custom styling
/// </summary>
public class TableGeneratorAgent : BaseAgent
{
    public override AgentType Type => AgentType.TableGenerator;

    public override IReadOnlyList<AgentCapability> Capabilities =>
        new List<AgentCapability> { AgentCapability.GenerateTables };

    public TableGeneratorAgent(ILogger logger)
        : base(logger, "TableGenerator")
    {
    }

    protected override async Task<AgentResult> ExecuteTaskAsync(AgentTask task, CancellationToken cancellationToken)
    {
        var startTime = DateTime.UtcNow;

        try
        {
            _logger.LogInformation($"📋 TableGeneratorAgent starting table generation");

            var config = GetParameter<TableConfiguration>(task, "tableConfig");
            if (config == null)
            {
                return AgentResult.Failure(
                    task.TaskId,
                    AgentId,
                    "Table configuration not provided");
            }

            // Generate table HTML
            string tableHtml = GenerateTableHtml(config);

            // Generate DataTables JavaScript if features enabled
            string scriptCode = config.Features.Search || config.Features.Sort || config.Features.Filter
                ? GenerateDataTablesScript(config)
                : string.Empty;

            // Generate full HTML output
            string htmlOutput = GenerateHtmlWrapper(config, tableHtml, scriptCode);

            // Save output if requested
            string? outputPath = GetParameter<string>(task, "outputPath");
            if (!string.IsNullOrEmpty(outputPath))
            {
                await File.WriteAllTextAsync(outputPath, htmlOutput);
                _logger.LogInformation($"✅ Table saved to {outputPath}");
            }

            var result = AgentResult.Success(task.TaskId, AgentId)
                .WithData("tableHtml", tableHtml)
                .WithData("scriptCode", scriptCode)
                .WithData("htmlOutput", htmlOutput)
                .WithData("tableId", config.TableId)
                .WithData("rowCount", config.Data.Count)
                .WithData("columnCount", config.Columns.Count)
                .WithData("generationTimeMs", (DateTime.UtcNow - startTime).TotalMilliseconds);

            _logger.LogInformation($"✅ Table generated successfully: {config.Data.Count} rows, {config.Columns.Count} columns");

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error generating table");
            return AgentResult.Failure(task.TaskId, AgentId, ex.Message);
        }
    }

    private string GenerateTableHtml(TableConfiguration config)
    {
        var sb = new StringBuilder();

        // Wrapper div
        if (config.Styling.Responsive)
        {
            sb.AppendLine("<div class='table-responsive'>");
        }

        // Title
        if (!string.IsNullOrEmpty(config.Title))
        {
            sb.AppendLine($"<h3>{config.Title}</h3>");
        }

        if (!string.IsNullOrEmpty(config.Description))
        {
            sb.AppendLine($"<p class='text-muted'>{config.Description}</p>");
        }

        // Table
        var tableClasses = new List<string> { "table" };
        if (config.Styling.Striped) tableClasses.Add("table-striped");
        if (config.Styling.Bordered) tableClasses.Add("table-bordered");
        if (config.Styling.Hover) tableClasses.Add("table-hover");
        if (config.Styling.Compact) tableClasses.Add("table-sm");

        sb.AppendLine($"<table id='{config.TableId}' class='{string.Join(" ", tableClasses)}'>");

        // Header
        sb.AppendLine("  <thead style='background: linear-gradient(135deg, " +
            $"{config.Styling.HeaderBackground} 0%, {AdjustColorBrightness(config.Styling.HeaderBackground, -20)} 100%); " +
            $"color: {config.Styling.HeaderTextColor};'>");
        sb.AppendLine("    <tr>");

        foreach (var column in config.Columns.Where(c => c.Visible))
        {
            var style = !string.IsNullOrEmpty(column.Width) ? $" style='width: {column.Width}'" : "";
            sb.AppendLine($"      <th{style}>{column.Label}</th>");
        }

        sb.AppendLine("    </tr>");
        sb.AppendLine("  </thead>");

        // Body
        sb.AppendLine("  <tbody>");

        foreach (var row in config.Data)
        {
            sb.AppendLine("    <tr>");

            foreach (var column in config.Columns.Where(c => c.Visible))
            {
                var value = row.ContainsKey(column.Key) ? row[column.Key] : null;
                var formattedValue = FormatCellValue(value, column);
                var alignStyle = $" style='text-align: {column.Align}'";

                sb.AppendLine($"      <td{alignStyle}>{formattedValue}</td>");
            }

            sb.AppendLine("    </tr>");
        }

        sb.AppendLine("  </tbody>");
        sb.AppendLine("</table>");

        if (config.Styling.Responsive)
        {
            sb.AppendLine("</div>");
        }

        return sb.ToString();
    }

    private string FormatCellValue(object? value, TableColumn column)
    {
        if (value == null) return "-";

        return column.DataType switch
        {
            ColumnDataType.Number => Convert.ToDouble(value).ToString("N0"),
            ColumnDataType.Decimal => Convert.ToDouble(value).ToString("N2"),
            ColumnDataType.Currency => Convert.ToDouble(value).ToString("C2"),
            ColumnDataType.Percentage => (Convert.ToDouble(value) * 100).ToString("N2") + "%",
            ColumnDataType.Date => Convert.ToDateTime(value).ToString("yyyy-MM-dd"),
            ColumnDataType.DateTime => Convert.ToDateTime(value).ToString("yyyy-MM-dd HH:mm"),
            ColumnDataType.Boolean => Convert.ToBoolean(value) ? "✓" : "✗",
            ColumnDataType.Html => value.ToString() ?? "",
            ColumnDataType.Link => $"<a href='{value}' target='_blank'>{value}</a>",
            _ => value.ToString() ?? ""
        };
    }

    private string GenerateDataTablesScript(TableConfiguration config)
    {
        var sb = new StringBuilder();

        sb.AppendLine($"$(document).ready(function() {{");
        sb.AppendLine($"  $('#{config.TableId}').DataTable({{");

        // Features
        sb.AppendLine($"    searching: {config.Features.Search.ToString().ToLower()},");
        sb.AppendLine($"    ordering: {config.Features.Sort.ToString().ToLower()},");
        sb.AppendLine($"    paging: {config.Pagination.Enabled.ToString().ToLower()},");
        sb.AppendLine($"    info: {config.Pagination.ShowTotal.ToString().ToLower()},");

        if (config.Pagination.Enabled)
        {
            sb.AppendLine($"    pageLength: {config.Pagination.PageSize},");
            sb.AppendLine($"    lengthMenu: {JsonSerializer.Serialize(config.Pagination.PageSizeOptions)},");
        }

        // Column definitions
        sb.AppendLine("    columnDefs: [");

        for (int i = 0; i < config.Columns.Count; i++)
        {
            var column = config.Columns[i];
            sb.AppendLine($"      {{ targets: {i}, orderable: {column.Sortable.ToString().ToLower()}, visible: {column.Visible.ToString().ToLower()} }},");
        }

        sb.AppendLine("    ],");

        // Buttons for export
        if (config.Export.Enabled)
        {
            sb.AppendLine("    dom: 'Bfrtip',");
            sb.AppendLine("    buttons: [");

            foreach (var format in config.Export.Formats)
            {
                var buttonConfig = format.ToLower() switch
                {
                    "csv" => "'csv'",
                    "excel" => "'excel'",
                    "pdf" => "'pdf'",
                    "json" => "{ text: 'JSON', action: function(e, dt, button, config) { " +
                              "var data = dt.buttons.exportData(); " +
                              "$.fn.dataTable.fileSave(new Blob([JSON.stringify(data)]), 'export.json'); " +
                              "}}",
                    _ => $"'{format}'"
                };

                sb.AppendLine($"      {buttonConfig},");
            }

            sb.AppendLine("    ],");
        }

        // Styling
        sb.AppendLine($"    language: {{");
        sb.AppendLine($"      search: 'Buscar:',");
        sb.AppendLine($"      lengthMenu: 'Mostrar _MENU_ registros',");
        sb.AppendLine($"      info: 'Mostrando _START_ a _END_ de _TOTAL_ registros',");
        sb.AppendLine($"      paginate: {{ first: 'Primero', last: 'Último', next: 'Siguiente', previous: 'Anterior' }}");
        sb.AppendLine($"    }}");

        sb.AppendLine("  });");
        sb.AppendLine("});");

        return sb.ToString();
    }

    private string GenerateHtmlWrapper(TableConfiguration config, string tableHtml, string scriptCode)
    {
        var useDataTables = config.Features.Search || config.Features.Sort || config.Export.Enabled;

        var datatablesLinks = useDataTables
            ? @"
    <link rel='stylesheet' href='https://cdn.datatables.net/1.13.7/css/dataTables.bootstrap5.min.css'>
    <link rel='stylesheet' href='https://cdn.datatables.net/buttons/2.4.2/css/buttons.bootstrap5.min.css'>
    <script src='https://code.jquery.com/jquery-3.7.1.min.js'></script>
    <script src='https://cdn.datatables.net/1.13.7/js/jquery.dataTables.min.js'></script>
    <script src='https://cdn.datatables.net/1.13.7/js/dataTables.bootstrap5.min.js'></script>
    <script src='https://cdn.datatables.net/buttons/2.4.2/js/dataTables.buttons.min.js'></script>
    <script src='https://cdn.datatables.net/buttons/2.4.2/js/buttons.bootstrap5.min.js'></script>
    <script src='https://cdnjs.cloudflare.com/ajax/libs/jszip/3.10.1/jszip.min.js'></script>
    <script src='https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.2.7/pdfmake.min.js'></script>
    <script src='https://cdn.datatables.net/buttons/2.4.2/js/buttons.html5.min.js'></script>
    <script src='https://cdn.datatables.net/buttons/2.4.2/js/buttons.print.min.js'></script>"
            : "";

        return $@"<!DOCTYPE html>
<html lang='es'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>{config.Title ?? "Data Table"}</title>
    <link href='https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css' rel='stylesheet'>{datatablesLinks}
    <style>
        body {{
            font-family: Inter, system-ui, sans-serif;
            padding: 30px;
            background-color: #f8f9fa;
        }}
        .table-container {{
            background: white;
            padding: 30px;
            border-radius: 12px;
            box-shadow: 0 2px 8px rgba(0,0,0,0.1);
        }}
        {config.Styling.CustomCss}
    </style>
</head>
<body>
    <div class='container-fluid'>
        <div class='table-container'>
            {tableHtml}
        </div>
    </div>
    {(useDataTables ? $"<script>{scriptCode}</script>" : "")}
</body>
</html>";
    }

    private string AdjustColorBrightness(string color, int amount)
    {
        // Simple color adjustment (would need proper implementation)
        return color;
    }
}
