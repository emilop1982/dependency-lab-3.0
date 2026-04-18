using System.ComponentModel.DataAnnotations;

namespace ResearchAutomation.API.Models.DTOs.SRO;

/// <summary>
/// Request for SRO (Social Reproduction Outcomes) data
/// </summary>
public class SRODataRequest
{
    /// <summary>
    /// Year to query (default: 2023)
    /// </summary>
    public int Year { get; set; } = 2023;

    /// <summary>
    /// List of ISO3 country codes to include (default: all 3 countries)
    /// </summary>
    public List<string>? Countries { get; set; }

    /// <summary>
    /// SRO dimensions to include: D1, D2, D3, D4, Sup (default: all)
    /// </summary>
    public List<string>? Levels { get; set; }

    /// <summary>
    /// Specific variables to include (default: all)
    /// </summary>
    public List<string>? Variables { get; set; }

    /// <summary>
    /// Whether to include time series data (multiple years)
    /// </summary>
    public bool IncludeTimeSeries { get; set; } = false;

    /// <summary>
    /// Start year for time series (if IncludeTimeSeries = true)
    /// </summary>
    public int? StartYear { get; set; }

    /// <summary>
    /// End year for time series (if IncludeTimeSeries = true)
    /// </summary>
    public int? EndYear { get; set; }
}
