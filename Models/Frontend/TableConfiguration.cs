using System.Text.Json.Serialization;

namespace ResearchAutomation.Agents.Models.Frontend;

/// <summary>
/// Configuration for table generation agents
/// Supports HTML tables, DataTables, Bootstrap tables, etc.
/// </summary>
public class TableConfiguration
{
    [JsonPropertyName("tableId")]
    public string TableId { get; set; } = Guid.NewGuid().ToString();

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("columns")]
    public List<TableColumn> Columns { get; set; } = new();

    [JsonPropertyName("data")]
    public List<Dictionary<string, object>> Data { get; set; } = new();

    [JsonPropertyName("styling")]
    public TableStyling Styling { get; set; } = new();

    [JsonPropertyName("features")]
    public TableFeatures Features { get; set; } = new();

    [JsonPropertyName("export")]
    public TableExportOptions Export { get; set; } = new();

    [JsonPropertyName("pagination")]
    public PaginationConfiguration Pagination { get; set; } = new();
}

public class TableColumn
{
    [JsonPropertyName("key")]
    public string Key { get; set; } = string.Empty;

    [JsonPropertyName("label")]
    public string Label { get; set; } = string.Empty;

    [JsonPropertyName("dataType")]
    public ColumnDataType DataType { get; set; } = ColumnDataType.Text;

    [JsonPropertyName("format")]
    public string? Format { get; set; }

    [JsonPropertyName("width")]
    public string? Width { get; set; }

    [JsonPropertyName("align")]
    public string Align { get; set; } = "left";

    [JsonPropertyName("sortable")]
    public bool Sortable { get; set; } = true;

    [JsonPropertyName("filterable")]
    public bool Filterable { get; set; } = true;

    [JsonPropertyName("visible")]
    public bool Visible { get; set; } = true;

    [JsonPropertyName("renderFunction")]
    public string? RenderFunction { get; set; }
}

public class TableStyling
{
    [JsonPropertyName("theme")]
    public string Theme { get; set; } = "bootstrap5";

    [JsonPropertyName("striped")]
    public bool Striped { get; set; } = true;

    [JsonPropertyName("bordered")]
    public bool Bordered { get; set; } = true;

    [JsonPropertyName("hover")]
    public bool Hover { get; set; } = true;

    [JsonPropertyName("compact")]
    public bool Compact { get; set; } = false;

    [JsonPropertyName("responsive")]
    public bool Responsive { get; set; } = true;

    [JsonPropertyName("customCss")]
    public string? CustomCss { get; set; }

    [JsonPropertyName("headerBackground")]
    public string HeaderBackground { get; set; } = "#667eea";

    [JsonPropertyName("headerTextColor")]
    public string HeaderTextColor { get; set; } = "#ffffff";
}

public class TableFeatures
{
    [JsonPropertyName("search")]
    public bool Search { get; set; } = true;

    [JsonPropertyName("sort")]
    public bool Sort { get; set; } = true;

    [JsonPropertyName("filter")]
    public bool Filter { get; set; } = true;

    [JsonPropertyName("columnResize")]
    public bool ColumnResize { get; set; } = false;

    [JsonPropertyName("columnReorder")]
    public bool ColumnReorder { get; set; } = false;

    [JsonPropertyName("rowSelection")]
    public bool RowSelection { get; set; } = false;

    [JsonPropertyName("fixedHeader")]
    public bool FixedHeader { get; set; } = false;

    [JsonPropertyName("fixedColumns")]
    public int FixedColumns { get; set; } = 0;
}

public class TableExportOptions
{
    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; } = true;

    [JsonPropertyName("formats")]
    public List<string> Formats { get; set; } = new() { "csv", "excel", "pdf", "json" };

    [JsonPropertyName("filename")]
    public string? Filename { get; set; }
}

public class PaginationConfiguration
{
    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; } = true;

    [JsonPropertyName("pageSize")]
    public int PageSize { get; set; } = 25;

    [JsonPropertyName("pageSizeOptions")]
    public List<int> PageSizeOptions { get; set; } = new() { 10, 25, 50, 100 };

    [JsonPropertyName("showTotal")]
    public bool ShowTotal { get; set; } = true;
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ColumnDataType
{
    Text,
    Number,
    Decimal,
    Currency,
    Percentage,
    Date,
    DateTime,
    Boolean,
    Html,
    Link
}
