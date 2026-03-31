namespace ResearchAutomation.API.Models.DTOs.SMC;

/// <summary>
/// Request model for State Mediating Capacity (SMC) components data
/// </summary>
public class SMCComponentsRequest
{
    /// <summary>
    /// Year to query (1995-2023)
    /// </summary>
    public int Year { get; set; } = 2023;

    /// <summary>
    /// Optional list of ISO3 country codes to filter
    /// </summary>
    public List<string>? Countries { get; set; }

    /// <summary>
    /// Region filter: "all", "latam", "asia", "developed", "emerging"
    /// </summary>
    public string Region { get; set; } = "all";

    /// <summary>
    /// List of SMC components to retrieve
    /// Available: SMC_index, SMC_mva, SMC_gfcf_public, SMC_kaopen, SMC_cbi, SMC_fdi_regulation, SMC_monetary_sov
    /// </summary>
    public List<string>? Components { get; set; }
}
