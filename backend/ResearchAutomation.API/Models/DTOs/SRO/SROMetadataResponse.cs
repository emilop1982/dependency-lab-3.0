namespace ResearchAutomation.API.Models.DTOs.SRO;

/// <summary>
/// Response containing variable metadata from SRO dictionary
/// </summary>
public class SROMetadataResponse
{
    /// <summary>
    /// List of variable metadata entries
    /// </summary>
    public List<VariableMetadata> Variables { get; set; } = new();

    /// <summary>
    /// Total number of variables in dictionary
    /// </summary>
    public int TotalVariables { get; set; }

    /// <summary>
    /// Dictionary source information
    /// </summary>
    public string Source { get; set; } = string.Empty;
}

/// <summary>
/// Metadata for a single SRO variable
/// </summary>
public class VariableMetadata
{
    /// <summary>
    /// World Bank indicator code (e.g., SL.AGR.EMPL.ZS)
    /// </summary>
    [CsvHelper.Configuration.Attributes.Name("code")]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Human-readable variable name
    /// </summary>
    [CsvHelper.Configuration.Attributes.Name("name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Thematic category (e.g., Food Sovereignty, Health)
    /// </summary>
    [CsvHelper.Configuration.Attributes.Name("category")]
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// SRO dimension (D1, D2, D3, D4)
    /// </summary>
    [CsvHelper.Configuration.Attributes.Name("dimension")]
    public string Dimension { get; set; } = string.Empty;

    /// <summary>
    /// Subdimension classification
    /// </summary>
    [CsvHelper.Configuration.Attributes.Name("subdimension")]
    public string Subdimension { get; set; } = string.Empty;

    /// <summary>
    /// Unit of measurement (%, years, per 1000, etc.)
    /// </summary>
    [CsvHelper.Configuration.Attributes.Name("unit")]
    public string Unit { get; set; } = string.Empty;

    /// <summary>
    /// Description of what the indicator measures
    /// </summary>
    [CsvHelper.Configuration.Attributes.Name("description")]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Interpretation guidance (how to read higher/lower values)
    /// </summary>
    [CsvHelper.Configuration.Attributes.Name("interpretation")]
    public string Interpretation { get; set; } = string.Empty;

    /// <summary>
    /// Data source (World Bank, FAO, WHO, etc.)
    /// </summary>
    [CsvHelper.Configuration.Attributes.Name("source")]
    public string Source { get; set; } = string.Empty;

    /// <summary>
    /// Direction: direct (higher=better), inverse (lower=better), neutral
    /// </summary>
    [CsvHelper.Configuration.Attributes.Name("direction")]
    public string Direction { get; set; } = string.Empty;
}
