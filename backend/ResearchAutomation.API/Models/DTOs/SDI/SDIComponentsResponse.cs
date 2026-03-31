using ResearchAutomation.API.Models.DTOs.Common;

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
    /// FD Component 1 - Capital Liabilities Structure
    /// </summary>
    public double? FD_comp1 { get; set; }

    /// <summary>
    /// FD Component 2 - Exchange Rate Volatility
    /// </summary>
    public double? FD_comp2 { get; set; }

    /// <summary>
    /// FD Component 3 - Capital Import Dependency
    /// </summary>
    public double? FD_comp3 { get; set; }

    /// <summary>
    /// FD Adjusted v2.0 - Financial Dependency modulated by Currency Hierarchy
    /// </summary>
    public double? FD_adj_v2 { get; set; }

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
    /// DD Adjusted v2.0 - Distributive Dependency modulated by Expanded Social Reproduction
    /// </summary>
    public double? DD_adj_v2 { get; set; }

    /// <summary>
    /// Integrated Synthetic Dependency Index (SDI) v1.5 - Legacy
    /// Calculated using PCA from all components
    /// </summary>
    public double? SDI { get; set; }

    /// <summary>
    /// Integrated Synthetic Dependency Index v2.0
    /// Uses adjusted FD and DD components, PCA-based methodology
    /// </summary>
    public double? SDI_v2_0 { get; set; }

    // ===== Currency Hierarchy (CH) Components =====
    // Modulate Financial Dependency (FD)

    /// <summary>
    /// Currency Hierarchy Index - Aggregate measure of position in global monetary hierarchy
    /// </summary>
    public double? CH_index { get; set; }

    /// <summary>
    /// Foreign Currency Debt (inverted) - Higher is better
    /// </summary>
    public double? CH_fc_debt_inverted { get; set; }

    /// <summary>
    /// Foreign Currency Debt Ratio
    /// </summary>
    public double? CH_fc_debt_ratio { get; set; }

    /// <summary>
    /// SDR Weight - Weight in IMF Special Drawing Rights basket
    /// </summary>
    public double? CH_sdr_weight { get; set; }

    /// <summary>
    /// Swap Access - Access to Federal Reserve swap lines
    /// </summary>
    public double? CH_swap_access { get; set; }

    /// <summary>
    /// FX Reserves - Foreign exchange reserves as % of GDP
    /// </summary>
    public double? CH_fx_reserves { get; set; }

    // ===== Expanded Social Reproduction (ESR) Components =====
    // Modulate Distributive Dependency (DD)

    /// <summary>
    /// Expanded Social Reproduction Index v2 - Aggregate measure of social reproduction capacity
    /// </summary>
    public double? ESR_v2 { get; set; }

    /// <summary>
    /// Life Expectancy - In years
    /// </summary>
    public double? ESR_life_exp { get; set; }

    /// <summary>
    /// Life Expectancy (normalized)
    /// </summary>
    public double? ESR_life_exp_norm { get; set; }

    /// <summary>
    /// Education (normalized) - Expected years of schooling
    /// </summary>
    public double? ESR_education_norm { get; set; }

    /// <summary>
    /// Female Labor Force Participation (normalized)
    /// </summary>
    public double? ESR_flfp_norm { get; set; }

    /// <summary>
    /// Maternal Mortality Ratio (normalized, inverted)
    /// </summary>
    public double? ESR_mmr_norm { get; set; }

    /// <summary>
    /// Food Sovereignty (normalized)
    /// </summary>
    public double? ESR_food_norm { get; set; }

    // ===== COMMERCIAL DEPENDENCY (CD) SUB-COMPONENTS =====

    public double? CD_Share_Primary_norm { get; set; }
    public double? CD_Share_High_norm { get; set; }
    public double? CD_VAX_IN { get; set; }
    public double? CD_VAX_IN_norm { get; set; }
    public double? CD_DFD_FVA { get; set; }
    public double? CD_DFD_FVA_norm { get; set; }
    public double? CD_Share_Prim { get; set; }
    public double? CD_Share_BRes { get; set; }
    public double? CD_Share_Low { get; set; }
    public double? CD_Share_MedHigh { get; set; }
    public double? CD_Share_High { get; set; }

    // ===== FINANCIAL DEPENDENCY (FD) SUB-COMPONENTS =====

    public double? FD_comp1_norm { get; set; }
    public double? FD_comp2_norm { get; set; }
    public double? FD_comp3_norm { get; set; }
    public double? FD_FDI_ratio { get; set; }
    public double? FD_FDI_ratio_norm { get; set; }
    public double? FD_Portfolio_ratio { get; set; }
    public double? FD_Portfolio_ratio_norm { get; set; }
    public double? FD_Debt_ratio { get; set; }
    public double? FD_Debt_ratio_norm { get; set; }
    public double? FD_Capital_Imports { get; set; }
    public double? FD_Capital_Imports_norm { get; set; }
    public double? FD_XR_volatility { get; set; }
    public double? FD_XR_CV { get; set; }

    // ===== PRODUCTIVE DEPENDENCY (PD) SUB-COMPONENTS =====

    public double? PD_PROD { get; set; }
    public double? PD_PROD_norm { get; set; }
    public double? PD_WS { get; set; }
    public double? PD_WS_norm { get; set; }
    public double? PD_WS_norm_PD { get; set; }
    public double? PD_GFK { get; set; }
    public double? PD_GFK_norm { get; set; }
    public double? PD_GFK_ratio { get; set; }
    public double? PD_GFK_ratio_norm { get; set; }

    // ===== TECHNOLOGICAL DEPENDENCY (TD) SUB-COMPONENTS =====

    public double? TD_tech_sectoral_bias_raw { get; set; }
    public double? TD_tech_sectoral_bias_norm { get; set; }
    public double? TD_GVC_Backward_Index { get; set; }
    public double? TD_GVC_Backward_Index_norm { get; set; }
    public double? TD_DFD_FVA { get; set; }
    public double? TD_DFD_FVA_norm { get; set; }
    public double? TD_VAX_IN { get; set; }
    public double? TD_VAX_IN_norm { get; set; }

    // ===== NETWORK DEPENDENCY (ND) SUB-COMPONENTS =====

    public double? ND_network_asymmetry_raw { get; set; }
    public double? ND_network_asymmetry_norm { get; set; }
    public double? ND_betweenness { get; set; }
    public double? ND_betweenness_norm { get; set; }
    public double? ND_degree_out { get; set; }
    public double? ND_degree_in { get; set; }
    public double? ND_weighted_out { get; set; }
    public double? ND_weighted_in { get; set; }
    public double? ND_Degree_Asymmetry { get; set; }

    // ===== DISTRIBUTIVE DEPENDENCY (DD) SUB-COMPONENTS =====

    public double? DD_surplus_extraction_raw { get; set; }
    public double? DD_surplus_extraction_norm { get; set; }
    public double? DD_surplus_extraction { get; set; }
    public double? DD_WS_norm_DD { get; set; }
    public double? DD_FFD_DVA { get; set; }
    public double? DD_FFD_DVA_norm { get; set; }
    public double? DD_FFD_DVA_ratio { get; set; }
    public double? DD_FFD_DVA_ratio_norm { get; set; }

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
