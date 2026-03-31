namespace ResearchAutomation.Agents.Models.Network;

/// <summary>
/// Complete trade network graph
/// Directed graph with countries as nodes and trade flows as edges
/// </summary>
public class TradeNetwork
{
    /// <summary>
    /// Unique identifier for this network
    /// </summary>
    public string NetworkId { get; set; } = Guid.NewGuid().ToString();

    /// <summary>
    /// Year of network snapshot
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Network name/description
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Level of analysis
    /// </summary>
    public NetworkAnalysisLevel AnalysisLevel { get; set; }

    /// <summary>
    /// Technology category (if analysis level is by_technology)
    /// </summary>
    public LallCategory? TechnologyCategory { get; set; }

    // ========== NETWORK STRUCTURE ==========

    /// <summary>
    /// All nodes (countries) in the network
    /// </summary>
    public List<NetworkNode> Nodes { get; set; } = new();

    /// <summary>
    /// All edges (trade flows) in the network
    /// </summary>
    public List<NetworkEdge> Edges { get; set; } = new();

    /// <summary>
    /// Number of nodes
    /// </summary>
    public int NodeCount => Nodes.Count;

    /// <summary>
    /// Number of edges
    /// </summary>
    public int EdgeCount => Edges.Count;

    // ========== NETWORK STATISTICS ==========

    /// <summary>
    /// Network density (actual edges / possible edges)
    /// For directed graph: edges / (n * (n-1))
    /// </summary>
    public double Density
    {
        get
        {
            if (NodeCount < 2) return 0;
            var possibleEdges = NodeCount * (NodeCount - 1);
            return (double)EdgeCount / possibleEdges;
        }
    }

    /// <summary>
    /// Whether the network is connected (all nodes reachable)
    /// </summary>
    public bool IsConnected { get; set; }

    /// <summary>
    /// Number of connected components
    /// </summary>
    public int ComponentCount { get; set; }

    /// <summary>
    /// Network diameter (longest shortest path)
    /// </summary>
    public int? Diameter { get; set; }

    /// <summary>
    /// Average path length
    /// </summary>
    public double? AveragePathLength { get; set; }

    /// <summary>
    /// Average clustering coefficient
    /// </summary>
    public double? AverageClustering { get; set; }

    /// <summary>
    /// Total trade volume in network (USD)
    /// </summary>
    public double TotalTradeVolume { get; set; }

    // ========== CENTRALITY RESULTS ==========

    /// <summary>
    /// Centrality metrics for all nodes
    /// </summary>
    public List<CentralityMetrics> CentralityMetrics { get; set; } = new();

    /// <summary>
    /// Structural positions for all nodes
    /// </summary>
    public List<StructuralPosition> StructuralPositions { get; set; } = new();

    // ========== COMMUNITY DETECTION ==========

    /// <summary>
    /// Number of communities detected
    /// </summary>
    public int? CommunityCount { get; set; }

    /// <summary>
    /// Modularity score of community structure (-1 to 1)
    /// </summary>
    public double? Modularity { get; set; }

    /// <summary>
    /// Community detection algorithm used
    /// </summary>
    public string? CommunityAlgorithm { get; set; }

    // ========== METADATA ==========

    /// <summary>
    /// When this network was created
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Data sources used
    /// </summary>
    public List<string> DataSources { get; set; } = new();

    /// <summary>
    /// Processing notes or warnings
    /// </summary>
    public List<string> Notes { get; set; } = new();

    // ========== HELPER METHODS ==========

    /// <summary>
    /// Get node by ISO3
    /// </summary>
    public NetworkNode? GetNode(string iso3) =>
        Nodes.FirstOrDefault(n => n.ISO3 == iso3);

    /// <summary>
    /// Get edge between two countries
    /// </summary>
    public NetworkEdge? GetEdge(string sourceISO3, string targetISO3) =>
        Edges.FirstOrDefault(e => e.SourceISO3 == sourceISO3 && e.TargetISO3 == targetISO3);

    /// <summary>
    /// Get all edges where country is source (exports)
    /// </summary>
    public List<NetworkEdge> GetExports(string iso3) =>
        Edges.Where(e => e.SourceISO3 == iso3).ToList();

    /// <summary>
    /// Get all edges where country is target (imports)
    /// </summary>
    public List<NetworkEdge> GetImports(string iso3) =>
        Edges.Where(e => e.TargetISO3 == iso3).ToList();

    /// <summary>
    /// Get all trade partners of a country
    /// </summary>
    public List<string> GetPartners(string iso3)
    {
        var exports = GetExports(iso3).Select(e => e.TargetISO3);
        var imports = GetImports(iso3).Select(e => e.SourceISO3);
        return exports.Union(imports).Distinct().ToList();
    }

    /// <summary>
    /// Get subnetwork for specific countries
    /// </summary>
    public TradeNetwork GetSubnetwork(List<string> countryISO3s)
    {
        return new TradeNetwork
        {
            Year = this.Year,
            Name = $"{this.Name} (Subnetwork)",
            AnalysisLevel = this.AnalysisLevel,
            TechnologyCategory = this.TechnologyCategory,
            Nodes = Nodes.Where(n => countryISO3s.Contains(n.ISO3)).ToList(),
            Edges = Edges.Where(e => countryISO3s.Contains(e.SourceISO3) &&
                                     countryISO3s.Contains(e.TargetISO3)).ToList()
        };
    }
}

/// <summary>
/// Network analysis level
/// </summary>
public enum NetworkAnalysisLevel
{
    /// <summary>
    /// Aggregate all products (total bilateral trade)
    /// </summary>
    Aggregate,

    /// <summary>
    /// By individual HS6 product
    /// </summary>
    ByProduct,

    /// <summary>
    /// By Lall technology category
    /// </summary>
    ByTechnologyCategory,

    /// <summary>
    /// By HS2 chapter
    /// </summary>
    ByHS2Chapter
}

/// <summary>
/// Parameters for building trade network
/// </summary>
public class TradeNetworkBuildParameters
{
    /// <summary>
    /// Year to build network for
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Level of analysis
    /// </summary>
    public NetworkAnalysisLevel AnalysisLevel { get; set; } = NetworkAnalysisLevel.Aggregate;

    /// <summary>
    /// Technology category (if ByTechnologyCategory)
    /// </summary>
    public LallCategory? TechnologyCategory { get; set; }

    /// <summary>
    /// Product filter (HS6 codes, if ByProduct)
    /// </summary>
    public List<string> ProductFilter { get; set; } = new();

    /// <summary>
    /// Countries to include (ISO3). If empty, include all.
    /// </summary>
    public List<string> CountryFilter { get; set; } = new();

    /// <summary>
    /// Minimum trade value to create an edge (USD)
    /// </summary>
    public double MinTradeValue { get; set; } = 0;

    /// <summary>
    /// Whether to include node properties from MACRODATABASE
    /// </summary>
    public bool IncludeMacroProperties { get; set; } = true;

    /// <summary>
    /// Whether to calculate centrality metrics
    /// </summary>
    public bool CalculateCentrality { get; set; } = true;

    /// <summary>
    /// Whether to detect communities
    /// </summary>
    public bool DetectCommunities { get; set; } = true;

    /// <summary>
    /// Whether to classify structural positions
    /// </summary>
    public bool ClassifyStructuralPositions { get; set; } = true;

    /// <summary>
    /// Whether to compute reverse flows for trade balance
    /// </summary>
    public bool ComputeReverseFlows { get; set; } = true;
}

/// <summary>
/// Result of network building operation
/// </summary>
public class TradeNetworkBuildResult
{
    /// <summary>
    /// The constructed network
    /// </summary>
    public TradeNetwork Network { get; set; } = new();

    /// <summary>
    /// Whether build was successful
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Build time
    /// </summary>
    public TimeSpan BuildTime { get; set; }

    /// <summary>
    /// Warnings during build
    /// </summary>
    public List<string> Warnings { get; set; } = new();

    /// <summary>
    /// Errors during build
    /// </summary>
    public List<string> Errors { get; set; } = new();

    /// <summary>
    /// Statistics summary
    /// </summary>
    public string Summary => $"Network {Network.Year}: {Network.NodeCount} countries, " +
                             $"{Network.EdgeCount} trade flows, density={Network.Density:F3}";
}

/// <summary>
/// Temporal evolution of trade network
/// </summary>
public class TemporalNetworkEvolution
{
    /// <summary>
    /// Networks for each year
    /// </summary>
    public List<TradeNetwork> Networks { get; set; } = new();

    /// <summary>
    /// Year range
    /// </summary>
    public (int StartYear, int EndYear) YearRange =>
        Networks.Any() ? (Networks.Min(n => n.Year), Networks.Max(n => n.Year)) : (0, 0);

    /// <summary>
    /// Countries present in all years
    /// </summary>
    public List<string> PersistentCountries { get; set; } = new();

    /// <summary>
    /// Structural breaks detected
    /// </summary>
    public List<StructuralBreak> StructuralBreaks { get; set; } = new();

    /// <summary>
    /// Countries that upgraded position
    /// </summary>
    public List<string> Upgraders { get; set; } = new();

    /// <summary>
    /// Countries that downgraded position
    /// </summary>
    public List<string> Downgraders { get; set; } = new();
}

/// <summary>
/// Structural break in network evolution
/// </summary>
public class StructuralBreak
{
    /// <summary>
    /// Year of structural break
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Countries affected
    /// </summary>
    public List<string> AffectedCountries { get; set; } = new();

    /// <summary>
    /// Type of break
    /// </summary>
    public string BreakType { get; set; } = string.Empty;

    /// <summary>
    /// Magnitude of change
    /// </summary>
    public double Magnitude { get; set; }

    /// <summary>
    /// Description of break
    /// </summary>
    public string Description { get; set; } = string.Empty;
}
