namespace ResearchAutomation.Agents.Models.Network;

/// <summary>
/// Represents a country as a node in the trade network
/// Combines trade network position with macroeconomic characteristics
/// </summary>
public class NetworkNode
{
    /// <summary>
    /// Country ISO3 code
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
    /// Year of network snapshot
    /// </summary>
    public int Year { get; set; }

    // ========== MACROECONOMIC PROPERTIES (from MACRODATABASE) ==========

    /// <summary>
    /// GDP in current USD
    /// </summary>
    public double? GDP { get; set; }

    /// <summary>
    /// Population
    /// </summary>
    public long? Population { get; set; }

    /// <summary>
    /// Foreign Direct Investment inflows
    /// </summary>
    public double? FDI { get; set; }

    /// <summary>
    /// Structural Dependency Index
    /// </summary>
    public double? SDI { get; set; }

    /// <summary>
    /// Global Value Chain backward participation
    /// </summary>
    public double? GVC_Backward { get; set; }

    // ========== TRADE PROPERTIES (from BACI) ==========

    /// <summary>
    /// Total exports (USD)
    /// </summary>
    public double TotalExports { get; set; }

    /// <summary>
    /// Total imports (USD)
    /// </summary>
    public double TotalImports { get; set; }

    /// <summary>
    /// Trade balance (exports - imports)
    /// </summary>
    public double TradeBalance => TotalExports - TotalImports;

    /// <summary>
    /// Number of export partners
    /// </summary>
    public int ExportPartners { get; set; }

    /// <summary>
    /// Number of import partners
    /// </summary>
    public int ImportPartners { get; set; }

    /// <summary>
    /// Total trade partners (unique countries)
    /// </summary>
    public int TotalPartners { get; set; }

    /// <summary>
    /// Technology export profile
    /// </summary>
    public TechnologyExportProfile? ExportProfile { get; set; }

    // ========== NETWORK CENTRALITY MEASURES ==========

    /// <summary>
    /// In-degree centrality (normalized, 0-1)
    /// Measures how many countries import from this country
    /// </summary>
    public double InDegreeCentrality { get; set; }

    /// <summary>
    /// Out-degree centrality (normalized, 0-1)
    /// Measures how many countries this country imports from
    /// </summary>
    public double OutDegreeCentrality { get; set; }

    /// <summary>
    /// Total degree centrality (average of in and out)
    /// </summary>
    public double DegreeCentrality => (InDegreeCentrality + OutDegreeCentrality) / 2;

    /// <summary>
    /// Betweenness centrality (normalized, 0-1)
    /// Measures country's role as intermediary in trade flows
    /// </summary>
    public double BetweennessCentrality { get; set; }

    /// <summary>
    /// Closeness centrality (normalized, 0-1)
    /// Measures average distance to all other countries
    /// </summary>
    public double ClosenessCentrality { get; set; }

    /// <summary>
    /// Eigenvector centrality (normalized, 0-1)
    /// Measures importance based on importance of trade partners
    /// </summary>
    public double EigenvectorCentrality { get; set; }

    /// <summary>
    /// PageRank score (Google's algorithm adapted to trade)
    /// </summary>
    public double? PageRank { get; set; }

    // ========== STRUCTURAL CLASSIFICATION ==========

    /// <summary>
    /// Structural position in world economy
    /// </summary>
    public StructuralPositionClass StructuralPosition { get; set; }

    /// <summary>
    /// Community/cluster ID (from community detection algorithm)
    /// </summary>
    public int? CommunityId { get; set; }

    /// <summary>
    /// Composite centrality score (weighted average of all metrics)
    /// </summary>
    public double CompositeCentralityScore { get; set; }

    // ========== VISUALIZATION PROPERTIES ==========

    /// <summary>
    /// X coordinate for network visualization
    /// </summary>
    public double? PositionX { get; set; }

    /// <summary>
    /// Y coordinate for network visualization
    /// </summary>
    public double? PositionY { get; set; }

    /// <summary>
    /// Node size for visualization (typically based on GDP or trade volume)
    /// </summary>
    public double NodeSize { get; set; }

    /// <summary>
    /// Node color (hex code) based on structural position
    /// </summary>
    public string NodeColor { get; set; } = "#3498DB";

    /// <summary>
    /// CSS classes for Cytoscape.js styling
    /// </summary>
    public List<string> CSSClasses { get; set; } = new();
}

/// <summary>
/// Structural position classification
/// </summary>
public enum StructuralPositionClass
{
    /// <summary>
    /// Core/Center countries (high centrality, high-tech exports)
    /// </summary>
    Center = 1,

    /// <summary>
    /// Semi-periphery countries (medium centrality, mixed exports)
    /// </summary>
    SemiPeriphery = 2,

    /// <summary>
    /// Periphery countries (low centrality, primary exports)
    /// </summary>
    Periphery = 3,

    /// <summary>
    /// Not yet classified
    /// </summary>
    Unclassified = 0
}
