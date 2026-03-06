namespace ResearchAutomation.API.Models.DTOs.SDI;

/// <summary>
/// Response DTO for SDI Components data
/// Contains all 6 dependency dimensions plus integrated SDI
/// </summary>
public class SDIComponentsResponse
{
    /// <summary>
    /// Year of the data
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Number of countries included
    /// </summary>
    public int CountriesCount { get; set; }

    /// <summary>
    /// List of country data with all components
    /// </summary>
    public List<CountrySDIComponents> Countries { get; set; } = new();

    /// <summary>
    /// Summary statistics for each component
    /// </summary>
    public ComponentStatistics Statistics { get; set; } = new();

    /// <summary>
    /// Available components in this response
    /// </summary>
    public List<string> AvailableComponents { get; set; } = new();
}

/// <summary>
/// SDI components data for a single country
/// </summary>
public class CountrySDIComponents
{
    /// <summary>
    /// ISO3 country code (e.g., "ARG", "BRA", "CHL")
    /// </summary>
    public string ISO3 { get; set; } = string.Empty;

    /// <summary>
    /// Country name
    /// </summary>
    public string CountryName { get; set; } = string.Empty;

    /// <summary>
    /// Commercial Dependency (CD) - Trade-based dependency
    /// </summary>
    public double? CD { get; set; }

    /// <summary>
    /// Financial Dependency (FD) - Financial flows dependency
    /// </summary>
    public double? FD { get; set; }

    /// <summary>
    /// Productive Dependency (PD) - Production structure dependency
    /// </summary>
    public double? PD { get; set; }

    /// <summary>
    /// Technological Dependency (TD) - Technology and innovation dependency
    /// </summary>
    public double? TD { get; set; }

    /// <summary>
    /// Network Dependency (ND) - Network position dependency
    /// </summary>
    public double? ND { get; set; }

    /// <summary>
    /// Distributive Dependency (DD) - Income distribution dependency
    /// </summary>
    public double? DD { get; set; }

    /// <summary>
    /// Integrated Synthetic Dependency Index (SDI)
    /// Calculated using PCA from all components
    /// </summary>
    public double? SDI { get; set; }

    /// <summary>
    /// Year of the data
    /// </summary>
    public int Year { get; set; }
}

/// <summary>
/// Statistical summary for each component
/// </summary>
public class ComponentStatistics
{
    public ComponentStats? CD { get; set; }
    public ComponentStats? FD { get; set; }
    public ComponentStats? PD { get; set; }
    public ComponentStats? TD { get; set; }
    public ComponentStats? ND { get; set; }
    public ComponentStats? DD { get; set; }
    public ComponentStats? SDI { get; set; }
}

/// <summary>
/// Basic statistics for a single component
/// </summary>
public class ComponentStats
{
    public double Mean { get; set; }
    public double Median { get; set; }
    public double StdDev { get; set; }
    public double Min { get; set; }
    public double Max { get; set; }
    public int Count { get; set; }
}
