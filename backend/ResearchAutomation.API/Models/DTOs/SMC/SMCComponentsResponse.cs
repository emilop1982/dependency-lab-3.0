using ResearchAutomation.API.Models.DTOs.Common;

namespace ResearchAutomation.API.Models.DTOs.SMC;

/// <summary>
/// Response model for State Mediating Capacity (SMC) components data
/// </summary>
public class SMCComponentsResponse
{
    /// <summary>
    /// Year of the data
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Number of countries in the response
    /// </summary>
    public int CountriesCount { get; set; }

    /// <summary>
    /// List of countries with their SMC components
    /// </summary>
    public List<CountrySMCComponents> Countries { get; set; } = new();

    /// <summary>
    /// Statistical summary for each component
    /// </summary>
    public SMCComponentStatistics Statistics { get; set; } = new();

    /// <summary>
    /// List of available SMC components in this response
    /// </summary>
    public List<string> AvailableComponents { get; set; } = new();
}

/// <summary>
/// SMC components data for a single country
/// </summary>
public class CountrySMCComponents
{
    /// <summary>
    /// ISO3 country code
    /// </summary>
    public string ISO3 { get; set; } = string.Empty;

    /// <summary>
    /// Country name
    /// </summary>
    public string CountryName { get; set; } = string.Empty;

    /// <summary>
    /// Year of the data
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Aggregate State Mediating Capacity Index (0-1, higher = greater capacity)
    /// </summary>
    public double? SMC_index { get; set; }

    /// <summary>
    /// Manufacturing Value Added (% GDP)
    /// Productive capacity indicator
    /// </summary>
    public double? SMC_mva { get; set; }

    /// <summary>
    /// Public Gross Fixed Capital Formation (% GDP)
    /// State investment capacity indicator
    /// </summary>
    public double? SMC_gfcf_public { get; set; }

    /// <summary>
    /// Capital Account Openness (Chinn-Ito Index)
    /// Higher = more open capital account
    /// </summary>
    public double? SMC_kaopen { get; set; }

    /// <summary>
    /// Central Bank Independence Index
    /// Institutional autonomy indicator
    /// </summary>
    public double? SMC_cbi { get; set; }

    /// <summary>
    /// FDI Regulatory Restrictiveness Index
    /// Higher = more restrictions on foreign investment
    /// </summary>
    public double? SMC_fdi_regulation { get; set; }
}

/// <summary>
/// Statistical summary for SMC components
/// </summary>
public class SMCComponentStatistics
{
    public ComponentStats? SMC_index { get; set; }
    public ComponentStats? SMC_mva { get; set; }
    public ComponentStats? SMC_gfcf_public { get; set; }
    public ComponentStats? SMC_kaopen { get; set; }
    public ComponentStats? SMC_cbi { get; set; }
    public ComponentStats? SMC_fdi_regulation { get; set; }
}
