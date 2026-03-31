using System.Text.Json;

namespace ResearchAutomation.Agents.Models.Frontend;

/// <summary>
/// Utility class for loading JSON templates for visualizations and reports
/// </summary>
public static class TemplateLoader
{
    private static readonly string TemplatesPath = "Models/Frontend/Templates";

    /// <summary>
    /// Load a chart configuration template
    /// </summary>
    public static ChartConfiguration LoadChartTemplate(string templateName)
    {
        var filePath = Path.Combine(TemplatesPath, $"{templateName}.json");

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Chart template not found: {templateName}");
        }

        var json = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<ChartConfiguration>(json, GetJsonOptions())
            ?? throw new InvalidOperationException($"Failed to deserialize chart template: {templateName}");
    }

    /// <summary>
    /// Load a table configuration template
    /// </summary>
    public static TableConfiguration LoadTableTemplate(string templateName)
    {
        var filePath = Path.Combine(TemplatesPath, $"{templateName}.json");

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Table template not found: {templateName}");
        }

        var json = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<TableConfiguration>(json, GetJsonOptions())
            ?? throw new InvalidOperationException($"Failed to deserialize table template: {templateName}");
    }

    /// <summary>
    /// Load a dashboard configuration template
    /// </summary>
    public static DashboardConfiguration LoadDashboardTemplate(string templateName)
    {
        var filePath = Path.Combine(TemplatesPath, $"{templateName}.json");

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Dashboard template not found: {templateName}");
        }

        var json = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<DashboardConfiguration>(json, GetJsonOptions())
            ?? throw new InvalidOperationException($"Failed to deserialize dashboard template: {templateName}");
    }

    /// <summary>
    /// Load a report configuration template
    /// </summary>
    public static ReportConfiguration LoadReportTemplate(string templateName)
    {
        var filePath = Path.Combine(TemplatesPath, $"{templateName}.json");

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Report template not found: {templateName}");
        }

        var json = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<ReportConfiguration>(json, GetJsonOptions())
            ?? throw new InvalidOperationException($"Failed to deserialize report template: {templateName}");
    }

    /// <summary>
    /// Get list of available chart templates
    /// </summary>
    public static List<string> GetAvailableChartTemplates()
    {
        return GetTemplatesByPattern("*-chart.json");
    }

    /// <summary>
    /// Get list of available table templates
    /// </summary>
    public static List<string> GetAvailableTableTemplates()
    {
        return GetTemplatesByPattern("*-table.json");
    }

    /// <summary>
    /// Get list of available dashboard templates
    /// </summary>
    public static List<string> GetAvailableDashboardTemplates()
    {
        return GetTemplatesByPattern("*-dashboard.json");
    }

    /// <summary>
    /// Get list of available report templates
    /// </summary>
    public static List<string> GetAvailableReportTemplates()
    {
        return GetTemplatesByPattern("*-report.json");
    }

    /// <summary>
    /// Save a custom template
    /// </summary>
    public static void SaveTemplate<T>(string templateName, T configuration)
    {
        var filePath = Path.Combine(TemplatesPath, $"{templateName}.json");
        var json = JsonSerializer.Serialize(configuration, GetJsonOptions());
        File.WriteAllText(filePath, json);
    }

    private static List<string> GetTemplatesByPattern(string pattern)
    {
        if (!Directory.Exists(TemplatesPath))
        {
            return new List<string>();
        }

        return Directory.GetFiles(TemplatesPath, pattern)
            .Select(Path.GetFileNameWithoutExtension)
            .Where(name => !string.IsNullOrEmpty(name))
            .ToList()!;
    }

    private static JsonSerializerOptions GetJsonOptions()
    {
        return new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true,
            Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
        };
    }
}
