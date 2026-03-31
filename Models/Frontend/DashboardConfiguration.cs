using System.Text.Json.Serialization;

namespace ResearchAutomation.Agents.Models.Frontend;

/// <summary>
/// Configuration for dashboard building agents
/// Defines layout, components, and interactions for dashboards
/// </summary>
public class DashboardConfiguration
{
    [JsonPropertyName("dashboardId")]
    public string DashboardId { get; set; } = Guid.NewGuid().ToString();

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("layout")]
    public DashboardLayout Layout { get; set; } = new();

    [JsonPropertyName("components")]
    public List<DashboardComponent> Components { get; set; } = new();

    [JsonPropertyName("theme")]
    public DashboardTheme Theme { get; set; } = new();

    [JsonPropertyName("interactivity")]
    public DashboardInteractivity Interactivity { get; set; } = new();

    [JsonPropertyName("refreshInterval")]
    public int? RefreshInterval { get; set; }
}

public class DashboardLayout
{
    [JsonPropertyName("type")]
    public LayoutType Type { get; set; } = LayoutType.Grid;

    [JsonPropertyName("columns")]
    public int Columns { get; set; } = 12;

    [JsonPropertyName("rows")]
    public int Rows { get; set; } = 6;

    [JsonPropertyName("gap")]
    public int Gap { get; set; } = 20;

    [JsonPropertyName("responsive")]
    public bool Responsive { get; set; } = true;

    [JsonPropertyName("breakpoints")]
    public Dictionary<string, int> Breakpoints { get; set; } = new()
    {
        { "xs", 576 },
        { "sm", 768 },
        { "md", 992 },
        { "lg", 1200 },
        { "xl", 1400 }
    };
}

public class DashboardComponent
{
    [JsonPropertyName("componentId")]
    public string ComponentId { get; set; } = Guid.NewGuid().ToString();

    [JsonPropertyName("type")]
    public ComponentType Type { get; set; }

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("position")]
    public ComponentPosition Position { get; set; } = new();

    [JsonPropertyName("dataSource")]
    public string? DataSource { get; set; }

    [JsonPropertyName("configuration")]
    public object? Configuration { get; set; }

    [JsonPropertyName("styling")]
    public ComponentStyling Styling { get; set; } = new();

    [JsonPropertyName("visibility")]
    public ComponentVisibility Visibility { get; set; } = new();
}

public class ComponentPosition
{
    [JsonPropertyName("row")]
    public int Row { get; set; }

    [JsonPropertyName("col")]
    public int Col { get; set; }

    [JsonPropertyName("width")]
    public int Width { get; set; } = 1;

    [JsonPropertyName("height")]
    public int Height { get; set; } = 1;
}

public class ComponentStyling
{
    [JsonPropertyName("backgroundColor")]
    public string? BackgroundColor { get; set; }

    [JsonPropertyName("borderRadius")]
    public int BorderRadius { get; set; } = 8;

    [JsonPropertyName("shadow")]
    public string Shadow { get; set; } = "0 2px 8px rgba(0,0,0,0.1)";

    [JsonPropertyName("padding")]
    public int Padding { get; set; } = 20;

    [JsonPropertyName("customCss")]
    public string? CustomCss { get; set; }
}

public class ComponentVisibility
{
    [JsonPropertyName("visible")]
    public bool Visible { get; set; } = true;

    [JsonPropertyName("condition")]
    public string? Condition { get; set; }

    [JsonPropertyName("roles")]
    public List<string>? Roles { get; set; }
}

public class DashboardTheme
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = "default";

    [JsonPropertyName("primaryColor")]
    public string PrimaryColor { get; set; } = "#667eea";

    [JsonPropertyName("secondaryColor")]
    public string SecondaryColor { get; set; } = "#764ba2";

    [JsonPropertyName("backgroundColor")]
    public string BackgroundColor { get; set; } = "#f8f9fa";

    [JsonPropertyName("textColor")]
    public string TextColor { get; set; } = "#212529";

    [JsonPropertyName("fontFamily")]
    public string FontFamily { get; set; } = "Inter, system-ui, sans-serif";

    [JsonPropertyName("darkMode")]
    public bool DarkMode { get; set; } = false;
}

public class DashboardInteractivity
{
    [JsonPropertyName("filters")]
    public List<DashboardFilter> Filters { get; set; } = new();

    [JsonPropertyName("globalActions")]
    public List<GlobalAction> GlobalActions { get; set; } = new();

    [JsonPropertyName("crossFiltering")]
    public bool CrossFiltering { get; set; } = false;
}

public class DashboardFilter
{
    [JsonPropertyName("filterId")]
    public string FilterId { get; set; } = Guid.NewGuid().ToString();

    [JsonPropertyName("label")]
    public string Label { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public FilterType Type { get; set; }

    [JsonPropertyName("field")]
    public string Field { get; set; } = string.Empty;

    [JsonPropertyName("options")]
    public List<string>? Options { get; set; }

    [JsonPropertyName("defaultValue")]
    public object? DefaultValue { get; set; }
}

public class GlobalAction
{
    [JsonPropertyName("actionId")]
    public string ActionId { get; set; } = Guid.NewGuid().ToString();

    [JsonPropertyName("label")]
    public string Label { get; set; } = string.Empty;

    [JsonPropertyName("icon")]
    public string? Icon { get; set; }

    [JsonPropertyName("action")]
    public string Action { get; set; } = string.Empty;

    [JsonPropertyName("confirmation")]
    public bool Confirmation { get; set; } = false;
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum LayoutType
{
    Grid,
    Flex,
    Flow,
    Stack
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ComponentType
{
    Chart,
    Table,
    Card,
    Metric,
    Text,
    Image,
    Filter,
    Button,
    CustomHtml
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum FilterType
{
    Dropdown,
    MultiSelect,
    DateRange,
    NumberRange,
    Search,
    Toggle
}
