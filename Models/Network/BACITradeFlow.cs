namespace ResearchAutomation.Agents.Models.Network;

/// <summary>
/// Raw trade flow from BACI database
/// Represents a single bilateral trade relationship for a specific product and year
/// BACI format: t (year), i (exporter), j (importer), k (HS6 product), v (value), q (quantity)
/// </summary>
public class BACITradeFlow
{
    /// <summary>
    /// Year of trade (1995-2023)
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Exporter country BACI code
    /// </summary>
    public int ExporterCode { get; set; }

    /// <summary>
    /// Importer country BACI code
    /// </summary>
    public int ImporterCode { get; set; }

    /// <summary>
    /// HS92 6-digit product code
    /// </summary>
    public string ProductCode { get; set; } = string.Empty;

    /// <summary>
    /// Trade value in thousands of USD
    /// </summary>
    public double ValueUSD { get; set; }

    /// <summary>
    /// Quantity in tons (may be null for some products)
    /// </summary>
    public double? QuantityTons { get; set; }

    /// <summary>
    /// Exporter ISO3 (mapped from ExporterCode)
    /// </summary>
    public string? ExporterISO3 { get; set; }

    /// <summary>
    /// Importer ISO3 (mapped from ImporterCode)
    /// </summary>
    public string? ImporterISO3 { get; set; }

    /// <summary>
    /// Lall technology category (classified from ProductCode)
    /// </summary>
    public LallCategory? TechnologyCategory { get; set; }

    /// <summary>
    /// Unit value (USD per ton) if quantity is available
    /// </summary>
    public double? UnitValue => QuantityTons.HasValue && QuantityTons > 0
        ? ValueUSD / QuantityTons.Value
        : null;
}

/// <summary>
/// Aggregated bilateral trade flows (all products combined)
/// </summary>
public class BilateralTradeFlow
{
    /// <summary>
    /// Year
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Exporter country ISO3
    /// </summary>
    public string ExporterISO3 { get; set; } = string.Empty;

    /// <summary>
    /// Importer country ISO3
    /// </summary>
    public string ImporterISO3 { get; set; } = string.Empty;

    /// <summary>
    /// Total trade value (USD, sum of all products)
    /// </summary>
    public double TotalValue { get; set; }

    /// <summary>
    /// Number of distinct products traded (HS6 count)
    /// </summary>
    public int ProductCount { get; set; }

    /// <summary>
    /// Trade intensity (normalized by GDP of both countries)
    /// </summary>
    public double? TradeIntensity { get; set; }

    /// <summary>
    /// Technology composition (breakdown by Lall categories)
    /// </summary>
    public TradeByTechnology? TechnologyComposition { get; set; }

    /// <summary>
    /// Whether this is a major trade relationship (> $1B)
    /// </summary>
    public bool IsMajorFlow => TotalValue > 1_000_000_000;

    /// <summary>
    /// Average technology level of trade
    /// </summary>
    public double AverageTechLevel => TechnologyComposition?.AverageTechLevel ?? 0;
}

/// <summary>
/// Parameters for loading BACI data
/// </summary>
public class BACILoadParameters
{
    /// <summary>
    /// Path to BACI data directory
    /// </summary>
    public string DataPath { get; set; } = string.Empty;

    /// <summary>
    /// Years to load (e.g., [1995, 2000, 2005, 2010, 2015, 2020, 2023])
    /// </summary>
    public List<int> Years { get; set; } = new();

    /// <summary>
    /// Countries to filter (ISO3 codes). If empty, load all countries.
    /// </summary>
    public List<string> CountryFilter { get; set; } = new();

    /// <summary>
    /// Products to filter (HS6 codes). If empty, load all products.
    /// </summary>
    public List<string> ProductFilter { get; set; } = new();

    /// <summary>
    /// Minimum trade value threshold (USD) to include a flow
    /// </summary>
    public double MinValueThreshold { get; set; } = 0;

    /// <summary>
    /// Whether to aggregate by technology category
    /// </summary>
    public bool AggregateBytechnology { get; set; } = true;

    /// <summary>
    /// Whether to compute bilateral flows (aggregating all products)
    /// </summary>
    public bool ComputeBilateralFlows { get; set; } = true;

    /// <summary>
    /// Maximum number of rows to load (for testing/debugging)
    /// </summary>
    public int? MaxRows { get; set; }
}

/// <summary>
/// Result of BACI data loading operation
/// </summary>
public class BACILoadResult
{
    /// <summary>
    /// Raw trade flows loaded
    /// </summary>
    public List<BACITradeFlow> RawFlows { get; set; } = new();

    /// <summary>
    /// Aggregated bilateral flows
    /// </summary>
    public List<BilateralTradeFlow> BilateralFlows { get; set; } = new();

    /// <summary>
    /// Trade by technology category
    /// </summary>
    public List<TradeByTechnology> TechnologyFlows { get; set; } = new();

    /// <summary>
    /// Total number of raw records loaded
    /// </summary>
    public int TotalRecords { get; set; }

    /// <summary>
    /// Number of unique country pairs
    /// </summary>
    public int UniqueCountryPairs { get; set; }

    /// <summary>
    /// Number of unique products
    /// </summary>
    public int UniqueProducts { get; set; }

    /// <summary>
    /// Total trade value loaded (USD)
    /// </summary>
    public double TotalTradeValue { get; set; }

    /// <summary>
    /// Years loaded
    /// </summary>
    public List<int> YearsLoaded { get; set; } = new();

    /// <summary>
    /// Processing time
    /// </summary>
    public TimeSpan ProcessingTime { get; set; }

    /// <summary>
    /// Warnings or issues during loading
    /// </summary>
    public List<string> Warnings { get; set; } = new();
}
