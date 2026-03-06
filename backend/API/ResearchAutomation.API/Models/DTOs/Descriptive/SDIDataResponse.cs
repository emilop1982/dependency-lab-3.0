namespace ResearchAutomation.API.Models.DTOs.Descriptive;

/// <summary>
/// Response DTO for Synthetic Dependency Index (SDI) data
/// </summary>
public class SDIDataResponse
{
    /// <summary>
    /// Dictionary mapping ISO3 country codes to SDI values
    /// Example: { "ARG": 0.45, "BRA": 0.38, "CHL": 0.41 }
    /// </summary>
    public Dictionary<string, double> CountrySDI { get; set; } = new();

    /// <summary>
    /// Average SDI value across all countries
    /// </summary>
    public double AverageSDI { get; set; }

    /// <summary>
    /// Maximum SDI value among countries
    /// </summary>
    public double MaxSDI { get; set; }

    /// <summary>
    /// Minimum SDI value among countries
    /// </summary>
    public double MinSDI { get; set; }

    /// <summary>
    /// Year of the data
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Region filter applied
    /// </summary>
    public string Region { get; set; } = "all";

    /// <summary>
    /// Number of countries included
    /// </summary>
    public int CountriesCount { get; set; }
}
