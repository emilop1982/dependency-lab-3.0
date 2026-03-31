namespace ResearchAutomation.Agents.Models.Network;

/// <summary>
/// Represents a directed trade flow edge in the network
/// Edge direction: Source (exporter) → Target (importer)
/// </summary>
public class NetworkEdge
{
    /// <summary>
    /// Unique edge identifier
    /// </summary>
    public string EdgeId => $"{SourceISO3}_{TargetISO3}_{Year}";

    /// <summary>
    /// Source country ISO3 (exporter)
    /// </summary>
    public string SourceISO3 { get; set; } = string.Empty;

    /// <summary>
    /// Target country ISO3 (importer)
    /// </summary>
    public string TargetISO3 { get; set; } = string.Empty;

    /// <summary>
    /// Year of trade flow
    /// </summary>
    public int Year { get; set; }

    // ========== TRADE VOLUME AND VALUE ==========

    /// <summary>
    /// Total trade value from source to target (USD)
    /// </summary>
    public double TradeValue { get; set; }

    /// <summary>
    /// Logarithm of trade value (for visualization scaling)
    /// </summary>
    public double LogTradeValue => TradeValue > 0 ? Math.Log10(TradeValue + 1) : 0;

    /// <summary>
    /// Number of distinct products traded (HS6 count)
    /// </summary>
    public int ProductCount { get; set; }

    // ========== TRADE BALANCE ==========

    /// <summary>
    /// Reverse flow value (target → source), if it exists
    /// </summary>
    public double? ReverseFlowValue { get; set; }

    /// <summary>
    /// Bilateral trade balance from source perspective
    /// Positive = source has surplus, Negative = source has deficit
    /// </summary>
    public double? TradeBalance => ReverseFlowValue.HasValue
        ? TradeValue - ReverseFlowValue.Value
        : null;

    /// <summary>
    /// Total bilateral trade (sum of both directions)
    /// </summary>
    public double? TotalBilateralTrade => ReverseFlowValue.HasValue
        ? TradeValue + ReverseFlowValue.Value
        : null;

    // ========== TECHNOLOGY COMPOSITION ==========

    /// <summary>
    /// Technology composition of trade flow
    /// </summary>
    public TradeByTechnology? TechnologyComposition { get; set; }

    /// <summary>
    /// Dominant technology category by value
    /// </summary>
    public LallCategory? DominantTechnology => TechnologyComposition?.DominantCategory;

    /// <summary>
    /// Average technology level (1-5 scale)
    /// </summary>
    public double AverageTechLevel => TechnologyComposition?.AverageTechLevel ?? 0;

    /// <summary>
    /// Share of high-tech products (0-1)
    /// </summary>
    public double HighTechShare => TechnologyComposition?.HighTechShare ?? 0;

    // ========== TRADE INTENSITY MEASURES ==========

    /// <summary>
    /// Trade intensity (normalized by source GDP)
    /// </summary>
    public double? TradeIntensity { get; set; }

    /// <summary>
    /// Dependency ratio (this flow as % of source's total exports)
    /// </summary>
    public double? DependencyRatio { get; set; }

    /// <summary>
    /// Whether this is a major trade flow (> $1 billion)
    /// </summary>
    public bool IsMajorFlow => TradeValue >= 1_000_000_000;

    /// <summary>
    /// Whether this is a strategic relationship (high dependency)
    /// </summary>
    public bool IsStrategicRelationship => DependencyRatio.HasValue && DependencyRatio.Value > 0.1;

    // ========== NETWORK PROPERTIES ==========

    /// <summary>
    /// Edge weight for network algorithms (typically log of trade value)
    /// </summary>
    public double Weight => LogTradeValue;

    /// <summary>
    /// Whether source and target are in same region
    /// </summary>
    public bool IsIntraRegional { get; set; }

    /// <summary>
    /// Whether source and target are in same community (from community detection)
    /// </summary>
    public bool IsIntraCommunity { get; set; }

    // ========== STRUCTURAL CHARACTERIZATION ==========

    /// <summary>
    /// Type of structural flow
    /// </summary>
    public StructuralFlowType FlowType { get; set; }

    /// <summary>
    /// Whether this represents a dependency relationship
    /// </summary>
    public bool IsDependencyRelationship => FlowType == StructuralFlowType.CenterToPeriphery &&
                                             DependencyRatio > 0.15;

    // ========== VISUALIZATION PROPERTIES ==========

    /// <summary>
    /// Edge width for visualization (scaled by log value)
    /// </summary>
    public double EdgeWidth => Math.Min(Math.Max(LogTradeValue / 2, 1), 10);

    /// <summary>
    /// Edge color (hex code) based on flow type or technology
    /// </summary>
    public string EdgeColor { get; set; } = "#95A5A6";

    /// <summary>
    /// Edge opacity (0-1)
    /// </summary>
    public double EdgeOpacity { get; set; } = 0.6;

    /// <summary>
    /// CSS classes for Cytoscape.js styling
    /// </summary>
    public List<string> CSSClasses { get; set; } = new();
}

/// <summary>
/// Type of structural trade flow
/// </summary>
public enum StructuralFlowType
{
    /// <summary>
    /// Trade between two center countries
    /// </summary>
    CenterToCenter,

    /// <summary>
    /// Center exports to periphery
    /// </summary>
    CenterToPeriphery,

    /// <summary>
    /// Periphery exports to center
    /// </summary>
    PeripheryToCenter,

    /// <summary>
    /// Trade between periphery countries
    /// </summary>
    PeripheryToPeriphery,

    /// <summary>
    /// Trade involving semi-periphery
    /// </summary>
    SemiPeripheryInvolved,

    /// <summary>
    /// Not yet classified
    /// </summary>
    Unclassified
}
