namespace ResearchAutomation.API.Models.DTOs.SDI;

/// <summary>
/// Request DTO for SDI Components data (CD, FD, PD, TD, ND, DD)
/// Based on López-Noguera (2025) methodology
/// </summary>
public class SDIComponentsRequest
{
    /// <summary>
    /// Year for which to retrieve SDI components (1995-2023)
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Optional list of specific countries (ISO3 codes)
    /// If null or empty, returns all available countries
    /// </summary>
    public List<string>? Countries { get; set; }

    /// <summary>
    /// Optional region filter: "all", "latam", "asia", "developed", "emerging"
    /// Default: "all"
    /// </summary>
    public string Region { get; set; } = "all";

    /// <summary>
    /// Include integrated SDI score in response
    /// Default: true
    /// </summary>
    public bool IncludeSDI { get; set; } = true;

    /// <summary>
    /// Specific components to retrieve (CD, FD, PD, TD, ND, DD)
    /// If null or empty, returns all components
    /// </summary>
    public List<string>? Components { get; set; }
}
