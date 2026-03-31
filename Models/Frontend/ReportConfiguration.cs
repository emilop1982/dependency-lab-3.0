using System.Text.Json.Serialization;

namespace ResearchAutomation.Agents.Models.Frontend;

/// <summary>
/// Configuration for HTML report generation agents
/// Supports multi-section reports with charts, tables, and narrative
/// </summary>
public class ReportConfiguration
{
    [JsonPropertyName("reportId")]
    public string ReportId { get; set; } = Guid.NewGuid().ToString();

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("subtitle")]
    public string? Subtitle { get; set; }

    [JsonPropertyName("authors")]
    public List<string> Authors { get; set; } = new();

    [JsonPropertyName("date")]
    public DateTime Date { get; set; } = DateTime.Now;

    [JsonPropertyName("sections")]
    public List<ReportSection> Sections { get; set; } = new();

    [JsonPropertyName("styling")]
    public ReportStyling Styling { get; set; } = new();

    [JsonPropertyName("export")]
    public ReportExportOptions Export { get; set; } = new();

    [JsonPropertyName("metadata")]
    public ReportMetadata Metadata { get; set; } = new();
}

public class ReportSection
{
    [JsonPropertyName("sectionId")]
    public string SectionId { get; set; } = Guid.NewGuid().ToString();

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("level")]
    public int Level { get; set; } = 1;

    [JsonPropertyName("content")]
    public List<ReportContent> Content { get; set; } = new();

    [JsonPropertyName("order")]
    public int Order { get; set; }

    [JsonPropertyName("collapsible")]
    public bool Collapsible { get; set; } = false;

    [JsonPropertyName("visible")]
    public bool Visible { get; set; } = true;
}

public class ReportContent
{
    [JsonPropertyName("contentId")]
    public string ContentId { get; set; } = Guid.NewGuid().ToString();

    [JsonPropertyName("type")]
    public ContentType Type { get; set; }

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("data")]
    public object? Data { get; set; }

    [JsonPropertyName("configuration")]
    public object? Configuration { get; set; }

    [JsonPropertyName("order")]
    public int Order { get; set; }
}

public class ReportStyling
{
    [JsonPropertyName("template")]
    public string Template { get; set; } = "professional";

    [JsonPropertyName("theme")]
    public ReportTheme Theme { get; set; } = new();

    [JsonPropertyName("layout")]
    public ReportLayout Layout { get; set; } = new();

    [JsonPropertyName("typography")]
    public Typography Typography { get; set; } = new();

    [JsonPropertyName("customCss")]
    public string? CustomCss { get; set; }
}

public class ReportTheme
{
    [JsonPropertyName("primaryColor")]
    public string PrimaryColor { get; set; } = "#667eea";

    [JsonPropertyName("secondaryColor")]
    public string SecondaryColor { get; set; } = "#764ba2";

    [JsonPropertyName("accentColor")]
    public string AccentColor { get; set; } = "#f093fb";

    [JsonPropertyName("backgroundColor")]
    public string BackgroundColor { get; set; } = "#ffffff";

    [JsonPropertyName("textColor")]
    public string TextColor { get; set; } = "#212529";

    [JsonPropertyName("borderColor")]
    public string BorderColor { get; set; } = "#dee2e6";
}

public class ReportLayout
{
    [JsonPropertyName("pageSize")]
    public string PageSize { get; set; } = "A4";

    [JsonPropertyName("orientation")]
    public string Orientation { get; set; } = "portrait";

    [JsonPropertyName("margins")]
    public Margins Margins { get; set; } = new();

    [JsonPropertyName("columnCount")]
    public int ColumnCount { get; set; } = 1;

    [JsonPropertyName("headerHeight")]
    public int HeaderHeight { get; set; } = 80;

    [JsonPropertyName("footerHeight")]
    public int FooterHeight { get; set; } = 60;
}

public class Margins
{
    [JsonPropertyName("top")]
    public int Top { get; set; } = 20;

    [JsonPropertyName("right")]
    public int Right { get; set; } = 20;

    [JsonPropertyName("bottom")]
    public int Bottom { get; set; } = 20;

    [JsonPropertyName("left")]
    public int Left { get; set; } = 20;
}

public class Typography
{
    [JsonPropertyName("fontFamily")]
    public string FontFamily { get; set; } = "Inter, system-ui, sans-serif";

    [JsonPropertyName("baseFontSize")]
    public int BaseFontSize { get; set; } = 16;

    [JsonPropertyName("headingFont")]
    public string HeadingFont { get; set; } = "Inter, system-ui, sans-serif";

    [JsonPropertyName("codeFont")]
    public string CodeFont { get; set; } = "Fira Code, monospace";

    [JsonPropertyName("lineHeight")]
    public double LineHeight { get; set; } = 1.6;
}

public class ReportExportOptions
{
    [JsonPropertyName("formats")]
    public List<string> Formats { get; set; } = new() { "html", "pdf", "docx" };

    [JsonPropertyName("filename")]
    public string? Filename { get; set; }

    [JsonPropertyName("includeTableOfContents")]
    public bool IncludeTableOfContents { get; set; } = true;

    [JsonPropertyName("includeExecutiveSummary")]
    public bool IncludeExecutiveSummary { get; set; } = true;

    [JsonPropertyName("includeAppendix")]
    public bool IncludeAppendix { get; set; } = false;

    [JsonPropertyName("watermark")]
    public string? Watermark { get; set; }
}

public class ReportMetadata
{
    [JsonPropertyName("version")]
    public string Version { get; set; } = "1.0.0";

    [JsonPropertyName("organization")]
    public string? Organization { get; set; }

    [JsonPropertyName("department")]
    public string? Department { get; set; }

    [JsonPropertyName("confidentiality")]
    public string Confidentiality { get; set; } = "Public";

    [JsonPropertyName("tags")]
    public List<string> Tags { get; set; } = new();

    [JsonPropertyName("customFields")]
    public Dictionary<string, string> CustomFields { get; set; } = new();
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ContentType
{
    Text,
    Markdown,
    Chart,
    Table,
    Image,
    Code,
    Formula,
    Divider,
    Alert,
    Quote,
    List,
    KeyValue,
    Metric
}
