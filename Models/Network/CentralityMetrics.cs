namespace ResearchAutomation.Agents.Models.Network;

/// <summary>
/// Complete set of centrality metrics for a country in the trade network
/// All metrics normalized to 0-1 scale for comparability
/// </summary>
public class CentralityMetrics
{
    /// <summary>
    /// Country ISO3
    /// </summary>
    public string ISO3 { get; set; } = string.Empty;

    /// <summary>
    /// Country name
    /// </summary>
    public string CountryName { get; set; } = string.Empty;

    /// <summary>
    /// Year of network snapshot
    /// </summary>
    public int Year { get; set; }

    // ========== DEGREE CENTRALITY ==========

    /// <summary>
    /// In-degree centrality (normalized, 0-1)
    /// Proportion of countries that import from this country
    /// High value = major exporter to many countries
    /// </summary>
    public double InDegreeCentrality { get; set; }

    /// <summary>
    /// Out-degree centrality (normalized, 0-1)
    /// Proportion of countries from which this country imports
    /// High value = diversified import sources
    /// </summary>
    public double OutDegreeCentrality { get; set; }

    /// <summary>
    /// Total degree centrality (average of in and out)
    /// </summary>
    public double DegreeCentrality => (InDegreeCentrality + OutDegreeCentrality) / 2;

    /// <summary>
    /// Raw in-degree (actual count of export partners)
    /// </summary>
    public int RawInDegree { get; set; }

    /// <summary>
    /// Raw out-degree (actual count of import partners)
    /// </summary>
    public int RawOutDegree { get; set; }

    // ========== BETWEENNESS CENTRALITY ==========

    /// <summary>
    /// Betweenness centrality (normalized, 0-1)
    /// Fraction of shortest paths between other countries that pass through this country
    /// High value = strategic intermediary position
    /// Economic interpretation: Gateway/hub role in global trade
    /// </summary>
    public double BetweennessCentrality { get; set; }

    /// <summary>
    /// Raw betweenness (actual count of shortest paths)
    /// </summary>
    public double RawBetweenness { get; set; }

    // ========== CLOSENESS CENTRALITY ==========

    /// <summary>
    /// Closeness centrality (normalized, 0-1)
    /// Inverse of average distance to all other countries
    /// High value = can reach all markets quickly (few intermediaries)
    /// Economic interpretation: Efficient market access
    /// </summary>
    public double ClosenessCentrality { get; set; }

    /// <summary>
    /// Average shortest path length to all other countries
    /// </summary>
    public double AveragePathLength { get; set; }

    // ========== EIGENVECTOR CENTRALITY ==========

    /// <summary>
    /// Eigenvector centrality (normalized, 0-1)
    /// Measures importance based on importance of trade partners
    /// High value = trades with other important countries
    /// Economic interpretation: Structural power in trade network
    /// </summary>
    public double EigenvectorCentrality { get; set; }

    // ========== ADDITIONAL METRICS ==========

    /// <summary>
    /// PageRank score
    /// Adapted from Google's algorithm, considers trade flow directions
    /// </summary>
    public double? PageRank { get; set; }

    /// <summary>
    /// Clustering coefficient
    /// Measures how connected a country's partners are to each other
    /// High value = part of dense trading bloc
    /// </summary>
    public double? ClusteringCoefficient { get; set; }

    /// <summary>
    /// Eccentricity (maximum distance to any other country)
    /// </summary>
    public int? Eccentricity { get; set; }

    // ========== COMPOSITE SCORES ==========

    /// <summary>
    /// Composite centrality score (weighted average of all metrics)
    /// Default weights: eigenvector 40%, degree 30%, betweenness 20%, closeness 10%
    /// </summary>
    public double CompositeCentralityScore { get; set; }

    /// <summary>
    /// Centrality rank among all countries (1 = most central)
    /// </summary>
    public int? CentralityRank { get; set; }

    /// <summary>
    /// Percentile rank (0-100, higher = more central)
    /// </summary>
    public double? PercentileRank { get; set; }

    // ========== TREND INDICATORS (for temporal analysis) ==========

    /// <summary>
    /// Change in composite score from previous year
    /// </summary>
    public double? YearOverYearChange { get; set; }

    /// <summary>
    /// Overall trend (increasing, stable, declining)
    /// </summary>
    public string? Trend { get; set; }
}

/// <summary>
/// Result of centrality calculation for entire network
/// </summary>
public class CentralityCalculationResult
{
    /// <summary>
    /// Centrality metrics for all countries
    /// </summary>
    public List<CentralityMetrics> Metrics { get; set; } = new();

    /// <summary>
    /// Year of network
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Number of countries in network
    /// </summary>
    public int CountryCount { get; set; }

    /// <summary>
    /// Number of trade links (edges)
    /// </summary>
    public int EdgeCount { get; set; }

    /// <summary>
    /// Network density (actual edges / possible edges)
    /// </summary>
    public double NetworkDensity { get; set; }

    /// <summary>
    /// Average clustering coefficient across all nodes
    /// </summary>
    public double? AverageClusteringCoefficient { get; set; }

    /// <summary>
    /// Network diameter (longest shortest path)
    /// </summary>
    public int? NetworkDiameter { get; set; }

    /// <summary>
    /// Top 10 most central countries by composite score
    /// </summary>
    public List<string> Top10Countries { get; set; } = new();

    /// <summary>
    /// Computation time
    /// </summary>
    public TimeSpan ComputationTime { get; set; }
}

/// <summary>
/// Parameters for centrality calculation
/// </summary>
public class CentralityCalculationParameters
{
    /// <summary>
    /// Whether to normalize all metrics to 0-1 scale
    /// </summary>
    public bool NormalizeMetrics { get; set; } = true;

    /// <summary>
    /// Whether to use weighted edges (by trade value)
    /// </summary>
    public bool UseWeightedEdges { get; set; } = true;

    /// <summary>
    /// Weights for composite score calculation
    /// </summary>
    public CentralityWeights Weights { get; set; } = new();

    /// <summary>
    /// Whether to calculate PageRank
    /// </summary>
    public bool CalculatePageRank { get; set; } = true;

    /// <summary>
    /// Whether to calculate clustering coefficient
    /// </summary>
    public bool CalculateClustering { get; set; } = true;

    /// <summary>
    /// PageRank damping factor (typically 0.85)
    /// </summary>
    public double PageRankDamping { get; set; } = 0.85;

    /// <summary>
    /// Maximum iterations for iterative algorithms
    /// </summary>
    public int MaxIterations { get; set; } = 100;
}

/// <summary>
/// Weights for composite centrality score
/// </summary>
public class CentralityWeights
{
    /// <summary>
    /// Weight for eigenvector centrality
    /// </summary>
    public double Eigenvector { get; set; } = 0.4;

    /// <summary>
    /// Weight for degree centrality
    /// </summary>
    public double Degree { get; set; } = 0.3;

    /// <summary>
    /// Weight for betweenness centrality
    /// </summary>
    public double Betweenness { get; set; } = 0.2;

    /// <summary>
    /// Weight for closeness centrality
    /// </summary>
    public double Closeness { get; set; } = 0.1;

    /// <summary>
    /// Validate that weights sum to 1.0
    /// </summary>
    public bool IsValid => Math.Abs((Eigenvector + Degree + Betweenness + Closeness) - 1.0) < 0.001;
}
