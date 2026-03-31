using System.Text.Json.Serialization;

namespace ResearchAutomation.Agents.Models.Frontend;

/// <summary>
/// Configuration for chart generation agents
/// Supports Plotly.js, Chart.js, and other visualization libraries
/// </summary>
public class ChartConfiguration
{
    [JsonPropertyName("chartId")]
    public string ChartId { get; set; } = Guid.NewGuid().ToString();

    [JsonPropertyName("chartType")]
    public ChartType ChartType { get; set; }

    [JsonPropertyName("library")]
    public ChartLibrary Library { get; set; } = ChartLibrary.Plotly;

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("subtitle")]
    public string? Subtitle { get; set; }

    [JsonPropertyName("xAxisLabel")]
    public string? XAxisLabel { get; set; }

    [JsonPropertyName("yAxisLabel")]
    public string? YAxisLabel { get; set; }

    [JsonPropertyName("width")]
    public int Width { get; set; } = 800;

    [JsonPropertyName("height")]
    public int Height { get; set; } = 600;

    [JsonPropertyName("responsive")]
    public bool Responsive { get; set; } = true;

    [JsonPropertyName("data")]
    public ChartData Data { get; set; } = new();

    [JsonPropertyName("styling")]
    public ChartStyling Styling { get; set; } = new();

    [JsonPropertyName("interactivity")]
    public ChartInteractivity Interactivity { get; set; } = new();

    [JsonPropertyName("exportOptions")]
    public ExportOptions ExportOptions { get; set; } = new();
}

public class ChartData
{
    [JsonPropertyName("series")]
    public List<DataSeries> Series { get; set; } = new();

    [JsonPropertyName("categories")]
    public List<string>? Categories { get; set; }

    [JsonPropertyName("dataSource")]
    public string? DataSource { get; set; }
}

public class DataSeries
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("values")]
    public List<double> Values { get; set; } = new();

    [JsonPropertyName("color")]
    public string? Color { get; set; }

    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("yAxis")]
    public int YAxis { get; set; } = 0;
}

public class ChartStyling
{
    [JsonPropertyName("theme")]
    public string Theme { get; set; } = "default";

    [JsonPropertyName("colorPalette")]
    public List<string> ColorPalette { get; set; } = new()
    {
        "#667eea", "#764ba2", "#f093fb", "#4facfe",
        "#43e97b", "#fa709a", "#fee140", "#30cfd0"
    };

    [JsonPropertyName("fontFamily")]
    public string FontFamily { get; set; } = "Inter, system-ui, sans-serif";

    [JsonPropertyName("backgroundColor")]
    public string BackgroundColor { get; set; } = "transparent";

    [JsonPropertyName("gridLines")]
    public bool GridLines { get; set; } = true;

    [JsonPropertyName("legend")]
    public LegendConfiguration Legend { get; set; } = new();
}

public class LegendConfiguration
{
    [JsonPropertyName("show")]
    public bool Show { get; set; } = true;

    [JsonPropertyName("position")]
    public string Position { get; set; } = "top";

    [JsonPropertyName("orientation")]
    public string Orientation { get; set; } = "horizontal";
}

public class ChartInteractivity
{
    [JsonPropertyName("tooltip")]
    public bool Tooltip { get; set; } = true;

    [JsonPropertyName("zoom")]
    public bool Zoom { get; set; } = true;

    [JsonPropertyName("pan")]
    public bool Pan { get; set; } = false;

    [JsonPropertyName("hover")]
    public bool Hover { get; set; } = true;

    [JsonPropertyName("clickable")]
    public bool Clickable { get; set; } = false;

    [JsonPropertyName("animations")]
    public bool Animations { get; set; } = true;
}

public class ExportOptions
{
    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; } = true;

    [JsonPropertyName("formats")]
    public List<string> Formats { get; set; } = new() { "png", "svg", "pdf" };

    [JsonPropertyName("filename")]
    public string? Filename { get; set; }
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ChartType
{
    Line,
    Bar,
    Scatter,
    Pie,
    Donut,
    Area,
    Heatmap,
    Box,
    Violin,
    Histogram,
    TimeSeries,
    Candlestick,
    Waterfall,
    Funnel,
    Gauge,
    Radar,
    Treemap,
    Sankey,
    Network
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ChartLibrary
{
    Plotly,
    ChartJs,
    D3,
    ApexCharts,
    ECharts
}
