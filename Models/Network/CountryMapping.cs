namespace ResearchAutomation.Agents.Models.Network;

/// <summary>
/// Mapping between BACI country codes and MACRODATABASE
/// Bridges trade data (BACI) with macroeconomic variables (MACRODATABASE)
/// </summary>
public class CountryMapping
{
    /// <summary>
    /// BACI numeric country code (e.g., 32 for Argentina)
    /// </summary>
    public int BACICode { get; set; }

    /// <summary>
    /// ISO 3-letter country code (e.g., ARG)
    /// </summary>
    public string ISO3 { get; set; } = string.Empty;

    /// <summary>
    /// Country name
    /// </summary>
    public string CountryName { get; set; } = string.Empty;

    /// <summary>
    /// Geographic region
    /// </summary>
    public string Region { get; set; } = string.Empty;

    /// <summary>
    /// GDP in current USD (from MACRODATABASE)
    /// </summary>
    public double? GDP { get; set; }

    /// <summary>
    /// Population (from MACRODATABASE)
    /// </summary>
    public long? Population { get; set; }

    /// <summary>
    /// Foreign Direct Investment inflows (from MACRODATABASE)
    /// </summary>
    public double? FDI { get; set; }

    /// <summary>
    /// Structural Dependency Index relative to USA (from MACRODATABASE)
    /// </summary>
    public double? SDI { get; set; }

    /// <summary>
    /// Global Value Chain backward participation index (from MACRODATABASE)
    /// </summary>
    public double? GVC_Backward { get; set; }

    /// <summary>
    /// Whether this country has data in MACRODATABASE
    /// </summary>
    public bool HasMacroData { get; set; }

    /// <summary>
    /// Whether this country has trade data in BACI
    /// </summary>
    public bool HasBACIData { get; set; }

    /// <summary>
    /// Structural group from MACRODATABASE (Centro, Semiperiferia, Periferia)
    /// </summary>
    public string? StructuralGroup { get; set; }
}

/// <summary>
/// Result of country mapping operation
/// </summary>
public class CountryMappingResult
{
    /// <summary>
    /// Successfully mapped countries
    /// </summary>
    public List<CountryMapping> Mappings { get; set; } = new();

    /// <summary>
    /// Total countries in BACI
    /// </summary>
    public int TotalBACICountries { get; set; }

    /// <summary>
    /// Total countries in MACRODATABASE
    /// </summary>
    public int TotalMacroCountries { get; set; }

    /// <summary>
    /// Countries with both BACI and MACRO data
    /// </summary>
    public int CountriesWithBothSources { get; set; }

    /// <summary>
    /// Countries only in BACI (no macro data)
    /// </summary>
    public List<string> BACIOnlyCountries { get; set; } = new();

    /// <summary>
    /// Countries only in MACRODATABASE (no trade data)
    /// </summary>
    public List<string> MacroOnlyCountries { get; set; } = new();

    /// <summary>
    /// Warnings or issues during mapping
    /// </summary>
    public List<string> Warnings { get; set; } = new();
}
