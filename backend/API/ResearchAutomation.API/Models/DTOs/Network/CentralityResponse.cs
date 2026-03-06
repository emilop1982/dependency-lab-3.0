namespace ResearchAutomation.API.Models.DTOs.Network;

/// <summary>
/// Response with centrality calculation results
/// </summary>
public class CentralityResponse
{
    /// <summary>
    /// Network ID
    /// </summary>
    public string NetworkId { get; set; } = string.Empty;

    /// <summary>
    /// Calculated centrality measures
    /// </summary>
    public Dictionary<string, CountryCentrality[]> Centralities { get; set; } = new();

    /// <summary>
    /// Top countries by composite centrality score
    /// </summary>
    public CountryCentrality[] TopCountries { get; set; } = Array.Empty<CountryCentrality>();

    /// <summary>
    /// Summary statistics for each measure
    /// </summary>
    public Dictionary<string, CentralityStats> Statistics { get; set; } = new();

    /// <summary>
    /// Time taken to calculate
    /// </summary>
    public TimeSpan Duration { get; set; }

    /// <summary>
    /// Output file path (if saved)
    /// </summary>
    public string? OutputFilePath { get; set; }

    /// <summary>
    /// Success message
    /// </summary>
    public string Message { get; set; } = string.Empty;
}

/// <summary>
/// Centrality values for a country
/// </summary>
public class CountryCentrality
{
    /// <summary>
    /// Country code (ISO3)
    /// </summary>
    public string Country { get; set; } = string.Empty;

    /// <summary>
    /// Country name
    /// </summary>
    public string? CountryName { get; set; }

    /// <summary>
    /// Degree centrality
    /// </summary>
    public double? Degree { get; set; }

    /// <summary>
    /// Betweenness centrality
    /// </summary>
    public double? Betweenness { get; set; }

    /// <summary>
    /// Closeness centrality
    /// </summary>
    public double? Closeness { get; set; }

    /// <summary>
    /// Eigenvector centrality
    /// </summary>
    public double? Eigenvector { get; set; }

    /// <summary>
    /// Composite centrality score (average of all measures)
    /// </summary>
    public double? CompositeScore { get; set; }

    /// <summary>
    /// Structural position (Center, Semi-Periphery, Periphery)
    /// </summary>
    public string? StructuralPosition { get; set; }
}

/// <summary>
/// Summary statistics for a centrality measure
/// </summary>
public class CentralityStats
{
    /// <summary>
    /// Measure name
    /// </summary>
    public string Measure { get; set; } = string.Empty;

    /// <summary>
    /// Minimum value
    /// </summary>
    public double Min { get; set; }

    /// <summary>
    /// Maximum value
    /// </summary>
    public double Max { get; set; }

    /// <summary>
    /// Mean value
    /// </summary>
    public double Mean { get; set; }

    /// <summary>
    /// Median value
    /// </summary>
    public double Median { get; set; }

    /// <summary>
    /// Standard deviation
    /// </summary>
    public double StdDev { get; set; }
}
