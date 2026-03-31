namespace ResearchAutomation.API.Models.DTOs.SRO;

/// <summary>
/// Response for SRO normalized indices
/// </summary>
public class SROIndicesResponse
{
    public int Year { get; set; }
    public List<CountrySROIndices> Countries { get; set; } = new();
    public SROIndicesMetadata Metadata { get; set; } = new();
}

/// <summary>
/// SRO indices for a single country
/// </summary>
public class CountrySROIndices
{
    [CsvHelper.Configuration.Attributes.Name("country")]
    public string Country { get; set; } = string.Empty;

    [CsvHelper.Configuration.Attributes.Name("iso3")]
    public string ISO3 { get; set; } = string.Empty;

    [CsvHelper.Configuration.Attributes.Name("year")]
    public int Year { get; set; }

    /// <summary>L1 - Material Foundations (0-1 scale)</summary>
    [CsvHelper.Configuration.Attributes.Name("L1_index")]
    public double? L1_index { get; set; }

    /// <summary>L2 - Transformation Capacity (0-1 scale)</summary>
    [CsvHelper.Configuration.Attributes.Name("L2_index")]
    public double? L2_index { get; set; }

    /// <summary>L3 - Human Capital (0-1 scale)</summary>
    [CsvHelper.Configuration.Attributes.Name("L3_index")]
    public double? L3_index { get; set; }

    /// <summary>L4 - Social Cohesion (0-1 scale)</summary>
    [CsvHelper.Configuration.Attributes.Name("L4_index")]
    public double? L4_index { get; set; }

    /// <summary>Sup - Supplementary Indicators (0-1 scale)</summary>
    [CsvHelper.Configuration.Attributes.Name("Sup_index")]
    public double? Sup_index { get; set; }

    /// <summary>Composite SRO Index (0-1 scale)</summary>
    [CsvHelper.Configuration.Attributes.Name("SRO_composite")]
    public double? SRO_composite { get; set; }
}

/// <summary>
/// Metadata for SRO indices
/// </summary>
public class SROIndicesMetadata
{
    public string Source { get; set; } = "SRO_INDICES.csv";
    public string Methodology { get; set; } = "Min-Max Normalization";
    public string Reference { get; set; } = "See docs/SRO_INDEX_METHODOLOGY.md";
    public DateTime GeneratedDate { get; set; }
    public int TotalObservations { get; set; }
    public string DataPeriod { get; set; } = string.Empty;
}
