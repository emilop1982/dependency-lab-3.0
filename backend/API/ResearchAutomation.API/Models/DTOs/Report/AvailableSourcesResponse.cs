namespace ResearchAutomation.API.Models.DTOs.Report;

/// <summary>
/// Response with all available data sources for report generation
/// </summary>
public class AvailableSourcesResponse
{
    /// <summary>
    /// Available network analyses
    /// </summary>
    public NetworkAnalysisSource[] NetworkAnalyses { get; set; } = Array.Empty<NetworkAnalysisSource>();

    /// <summary>
    /// Available SDI analyses
    /// </summary>
    public SDIAnalysisSource[] SDIAnalyses { get; set; } = Array.Empty<SDIAnalysisSource>();

    /// <summary>
    /// Available econometric models
    /// </summary>
    public EconometricModelSource[] EconometricModels { get; set; } = Array.Empty<EconometricModelSource>();

    /// <summary>
    /// Available literature papers (from RAG service)
    /// </summary>
    public LiteraturePaperSource[] LiteraturePapers { get; set; } = Array.Empty<LiteraturePaperSource>();

    /// <summary>
    /// Total count of available sources
    /// </summary>
    public int TotalSources { get; set; }

    /// <summary>
    /// Timestamp when sources were scanned
    /// </summary>
    public DateTime ScannedAt { get; set; }

    /// <summary>
    /// Message or status
    /// </summary>
    public string Message { get; set; } = string.Empty;
}

/// <summary>
/// Network analysis source available for reports
/// </summary>
public class NetworkAnalysisSource
{
    /// <summary>
    /// Network analysis ID (e.g., "network_2020")
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Display name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Year of analysis
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Number of countries in network
    /// </summary>
    public int CountryCount { get; set; }

    /// <summary>
    /// Number of edges (trade relationships)
    /// </summary>
    public int EdgeCount { get; set; }

    /// <summary>
    /// Technology level filter applied (if any)
    /// </summary>
    public string? TechLevel { get; set; }

    /// <summary>
    /// Network density
    /// </summary>
    public double Density { get; set; }

    /// <summary>
    /// Description
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// File path
    /// </summary>
    public string FilePath { get; set; } = string.Empty;

    /// <summary>
    /// File size in bytes
    /// </summary>
    public long FileSize { get; set; }

    /// <summary>
    /// Created date
    /// </summary>
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// SDI analysis source available for reports
/// </summary>
public class SDIAnalysisSource
{
    /// <summary>
    /// SDI analysis ID (e.g., "sdi-lac-2020")
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Display name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Region analyzed (e.g., "LAC", "Global", "Asia")
    /// </summary>
    public string Region { get; set; } = string.Empty;

    /// <summary>
    /// Year of analysis
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Number of countries included
    /// </summary>
    public int CountryCount { get; set; }

    /// <summary>
    /// Number of components analyzed (6 for full SDI)
    /// </summary>
    public int ComponentCount { get; set; }

    /// <summary>
    /// Average SDI score
    /// </summary>
    public double AverageSDI { get; set; }

    /// <summary>
    /// Description
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// File path
    /// </summary>
    public string FilePath { get; set; } = string.Empty;

    /// <summary>
    /// File size in bytes
    /// </summary>
    public long FileSize { get; set; }

    /// <summary>
    /// Created date
    /// </summary>
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// Econometric model source available for reports
/// </summary>
public class EconometricModelSource
{
    /// <summary>
    /// Model ID (e.g., "gravity_ppml_lac")
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Display name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Model type (e.g., "OLS", "PPML", "Gravity", "Panel")
    /// </summary>
    public string ModelType { get; set; } = string.Empty;

    /// <summary>
    /// Dependent variable
    /// </summary>
    public string DependentVariable { get; set; } = string.Empty;

    /// <summary>
    /// Number of observations
    /// </summary>
    public int Observations { get; set; }

    /// <summary>
    /// R-squared
    /// </summary>
    public double RSquared { get; set; }

    /// <summary>
    /// Adjusted R-squared
    /// </summary>
    public double AdjustedRSquared { get; set; }

    /// <summary>
    /// Number of significant variables (p < 0.05)
    /// </summary>
    public int SignificantVariables { get; set; }

    /// <summary>
    /// Description
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// File path
    /// </summary>
    public string FilePath { get; set; } = string.Empty;

    /// <summary>
    /// File size in bytes
    /// </summary>
    public long FileSize { get; set; }

    /// <summary>
    /// Created date
    /// </summary>
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// Literature paper source available from RAG service
/// </summary>
public class LiteraturePaperSource
{
    /// <summary>
    /// Paper ID
    /// </summary>
    public string PaperId { get; set; } = string.Empty;

    /// <summary>
    /// Paper title
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Authors
    /// </summary>
    public string Authors { get; set; } = string.Empty;

    /// <summary>
    /// Publication year
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Category (e.g., "dependency_theory", "trade_economics")
    /// </summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Number of chunks indexed
    /// </summary>
    public int ChunkCount { get; set; }

    /// <summary>
    /// Publisher
    /// </summary>
    public string? Publisher { get; set; }

    /// <summary>
    /// DOI
    /// </summary>
    public string? DOI { get; set; }

    /// <summary>
    /// URL
    /// </summary>
    public string? URL { get; set; }

    /// <summary>
    /// Formatted citation
    /// </summary>
    public string Citation { get; set; } = string.Empty;

    /// <summary>
    /// Indexed date
    /// </summary>
    public string? IndexedAt { get; set; }
}
