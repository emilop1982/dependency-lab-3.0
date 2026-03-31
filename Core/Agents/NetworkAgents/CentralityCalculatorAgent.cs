using ResearchAutomation.Agents.Core.Agents.Base;
using ResearchAutomation.Agents.Models.Network;
using Microsoft.Extensions.Logging;

namespace ResearchAutomation.Agents.Core.Agents.NetworkAgents;

/// <summary>
/// Agent responsible for calculating network centrality metrics
/// Implements: Degree, Betweenness, Closeness, Eigenvector centralities
/// All metrics normalized to 0-1 scale
/// Uses power iteration for eigenvector centrality
/// </summary>
public class CentralityCalculatorAgent : BaseAgent
{
    private const int MAX_EIGENVECTOR_ITERATIONS = 100;
    private const double EIGENVECTOR_TOLERANCE = 1e-6;

    public override AgentType Type => AgentType.CentralityCalculator;

    public override IReadOnlyList<AgentCapability> Capabilities =>
        new List<AgentCapability>
        {
            AgentCapability.CalculateCentrality
        };

    public CentralityCalculatorAgent(ILogger logger)
        : base(logger, "CentralityCalculator")
    {
    }

    protected override async Task<AgentResult> ExecuteTaskAsync(AgentTask task, CancellationToken cancellationToken)
    {
        var startTime = DateTime.UtcNow;

        try
        {
            _logger.LogInformation("📊 CentralityCalculatorAgent starting centrality calculation");

            // Extract parameters
            var network = GetParameter<TradeNetwork>(task, "network");
            var useWeighted = GetParameter<bool?>(task, "useWeighted") ?? true;

            if (network == null)
            {
                return AgentResult.Failure(task.TaskId, AgentId, "No network provided");
            }

            if (network.Nodes.Count == 0)
            {
                return AgentResult.Failure(task.TaskId, AgentId, "Network has no nodes");
            }

            _logger.LogInformation($"Calculating centralities for {network.Nodes.Count} nodes, {network.Edges.Count} edges");

            // Create node index mapping
            var nodeIndex = network.Nodes
                .Select((node, idx) => new { node.ISO3, Index = idx })
                .ToDictionary(x => x.ISO3, x => x.Index);

            // Calculate all centralities
            var metrics = new List<CentralityMetrics>();

            // 1. Degree Centrality
            _logger.LogInformation("Calculating degree centrality...");
            var degreeMetrics = CalculateDegreeCentrality(network, nodeIndex);

            // 2. Betweenness Centrality
            _logger.LogInformation("Calculating betweenness centrality...");
            var betweennessMetrics = CalculateBetweennessCentrality(network, nodeIndex, useWeighted);

            // 3. Closeness Centrality
            _logger.LogInformation("Calculating closeness centrality...");
            var closenessMetrics = CalculateClosenessCentrality(network, nodeIndex, useWeighted);

            // 4. Eigenvector Centrality
            _logger.LogInformation("Calculating eigenvector centrality...");
            var eigenvectorMetrics = CalculateEigenvectorCentrality(network, nodeIndex, useWeighted);

            // Combine all metrics
            for (int i = 0; i < network.Nodes.Count; i++)
            {
                var node = network.Nodes[i];
                var metric = new CentralityMetrics
                {
                    ISO3 = node.ISO3,
                    CountryName = node.ISO3,
                    Year = network.Year,

                    // Degree
                    InDegreeCentrality = degreeMetrics.inDegree[i],
                    OutDegreeCentrality = degreeMetrics.outDegree[i],
                    RawInDegree = degreeMetrics.rawInDegree[i],
                    RawOutDegree = degreeMetrics.rawOutDegree[i],

                    // Betweenness
                    BetweennessCentrality = betweennessMetrics[i].normalized,
                    RawBetweenness = betweennessMetrics[i].raw,

                    // Closeness
                    ClosenessCentrality = closenessMetrics[i].normalized,
                    AveragePathLength = closenessMetrics[i].avgPathLength,

                    // Eigenvector
                    EigenvectorCentrality = eigenvectorMetrics[i]
                };

                // Calculate composite score
                metric.CompositeCentralityScore = CalculateCompositeScore(metric);

                metrics.Add(metric);
            }

            // Rank countries by composite score
            var rankedMetrics = metrics
                .OrderByDescending(m => m.CompositeCentralityScore)
                .ToList();

            for (int i = 0; i < rankedMetrics.Count; i++)
            {
                rankedMetrics[i].CentralityRank = i + 1;
                rankedMetrics[i].PercentileRank = 100.0 * (rankedMetrics.Count - i) / rankedMetrics.Count;
            }

            // Update network nodes with centrality values
            UpdateNetworkNodes(network, metrics);

            // Add metrics to network
            network.CentralityMetrics = metrics;

            _logger.LogInformation($"✅ Centrality calculation complete: {metrics.Count} countries ranked");

            var duration = (DateTime.UtcNow - startTime).TotalSeconds;

            var result = AgentResult.Success(task.TaskId, AgentId)
                .WithData("centralityMetrics", metrics)
                .WithData("network", network)
                .WithData("topCountries", rankedMetrics.Take(10).Select(m => m.ISO3).ToList());

            result.Metadata["duration"] = duration.ToString("F3");
            result.Metadata["countriesRanked"] = metrics.Count.ToString();

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error calculating centrality metrics");
            return AgentResult.Failure(task.TaskId, AgentId, $"Centrality calculation failed: {ex.Message}", ex);
        }
    }

    private (double[] inDegree, double[] outDegree, int[] rawInDegree, int[] rawOutDegree) CalculateDegreeCentrality(
        TradeNetwork network,
        Dictionary<string, int> nodeIndex)
    {
        int n = network.Nodes.Count;
        var inDegree = new double[n];
        var outDegree = new double[n];
        var rawInDegree = new int[n];
        var rawOutDegree = new int[n];

        // Count connections for each node
        foreach (var edge in network.Edges)
        {
            if (nodeIndex.TryGetValue(edge.SourceISO3, out var sourceIdx) &&
                nodeIndex.TryGetValue(edge.TargetISO3, out var targetIdx))
            {
                rawOutDegree[sourceIdx]++;  // Source exports to target
                rawInDegree[targetIdx]++;    // Target imports from source
            }
        }

        // Normalize to 0-1 (divide by max possible connections)
        double normalizer = n > 1 ? n - 1 : 1;
        for (int i = 0; i < n; i++)
        {
            inDegree[i] = rawInDegree[i] / normalizer;
            outDegree[i] = rawOutDegree[i] / normalizer;
        }

        return (inDegree, outDegree, rawInDegree, rawOutDegree);
    }

    private (double normalized, double raw)[] CalculateBetweennessCentrality(
        TradeNetwork network,
        Dictionary<string, int> nodeIndex,
        bool useWeighted)
    {
        int n = network.Nodes.Count;
        var betweenness = new double[n];

        // Build adjacency structure for shortest path calculation
        var adjacency = BuildAdjacencyMatrix(network, nodeIndex, useWeighted);

        // For each pair of nodes, find shortest paths and count intermediaries
        for (int source = 0; source < n; source++)
        {
            // BFS/Dijkstra from this source
            var (distances, pathCounts, predecessors) = ComputeShortestPaths(adjacency, source);

            // Accumulate betweenness for nodes on shortest paths
            var dependency = new double[n];

            // Process nodes in order of decreasing distance
            var orderedNodes = Enumerable.Range(0, n)
                .Where(i => i != source && distances[i] < double.PositiveInfinity)
                .OrderByDescending(i => distances[i])
                .ToList();

            foreach (var w in orderedNodes)
            {
                foreach (var v in predecessors[w])
                {
                    if (pathCounts[w] > 0)
                    {
                        dependency[v] += (pathCounts[v] / pathCounts[w]) * (1 + dependency[w]);
                    }
                }

                if (w != source)
                {
                    betweenness[w] += dependency[w];
                }
            }
        }

        // Normalize betweenness
        // For directed graphs: divide by (n-1)(n-2)
        double normalizer = n > 2 ? (n - 1) * (n - 2) : 1;
        var result = new (double normalized, double raw)[n];

        for (int i = 0; i < n; i++)
        {
            result[i] = (betweenness[i] / normalizer, betweenness[i]);
        }

        return result;
    }

    private (double normalized, double avgPathLength)[] CalculateClosenessCentrality(
        TradeNetwork network,
        Dictionary<string, int> nodeIndex,
        bool useWeighted)
    {
        int n = network.Nodes.Count;
        var result = new (double normalized, double avgPathLength)[n];
        var adjacency = BuildAdjacencyMatrix(network, nodeIndex, useWeighted);

        for (int source = 0; source < n; source++)
        {
            var (distances, _, _) = ComputeShortestPaths(adjacency, source);

            // Sum distances to all reachable nodes
            double totalDistance = 0;
            int reachableCount = 0;

            for (int target = 0; target < n; target++)
            {
                if (target != source && distances[target] < double.PositiveInfinity)
                {
                    totalDistance += distances[target];
                    reachableCount++;
                }
            }

            // Closeness = (n-1) / sum_of_distances
            // Higher closeness = shorter average distance to others
            double closeness = 0;
            double avgPath = 0;

            if (reachableCount > 0 && totalDistance > 0)
            {
                closeness = reachableCount / totalDistance;
                avgPath = totalDistance / reachableCount;

                // Normalize to 0-1 by considering maximum possible closeness
                // Maximum closeness is when avgPath = 1 (direct connections to all)
                closeness = closeness / (n - 1);
            }

            result[source] = (closeness, avgPath);
        }

        return result;
    }

    private double[] CalculateEigenvectorCentrality(
        TradeNetwork network,
        Dictionary<string, int> nodeIndex,
        bool useWeighted)
    {
        int n = network.Nodes.Count;

        // Build adjacency matrix (transpose for incoming connections)
        var adjacency = new double[n, n];

        foreach (var edge in network.Edges)
        {
            if (nodeIndex.TryGetValue(edge.SourceISO3, out var sourceIdx) &&
                nodeIndex.TryGetValue(edge.TargetISO3, out var targetIdx))
            {
                double weight = useWeighted ? Math.Log10(edge.TradeValue + 1) : 1.0;
                adjacency[targetIdx, sourceIdx] = weight;  // Transpose: importance flows backward
            }
        }

        // Power iteration to find dominant eigenvector
        var centrality = new double[n];
        var nextCentrality = new double[n];

        // Initialize with equal values
        for (int i = 0; i < n; i++)
        {
            centrality[i] = 1.0 / Math.Sqrt(n);
        }

        // Iterate
        for (int iter = 0; iter < MAX_EIGENVECTOR_ITERATIONS; iter++)
        {
            // Multiply: nextCentrality = adjacency * centrality
            for (int i = 0; i < n; i++)
            {
                nextCentrality[i] = 0;
                for (int j = 0; j < n; j++)
                {
                    nextCentrality[i] += adjacency[i, j] * centrality[j];
                }
            }

            // Normalize
            double norm = Math.Sqrt(nextCentrality.Sum(x => x * x));
            if (norm > 0)
            {
                for (int i = 0; i < n; i++)
                {
                    nextCentrality[i] /= norm;
                }
            }

            // Check convergence
            double diff = 0;
            for (int i = 0; i < n; i++)
            {
                diff += Math.Abs(nextCentrality[i] - centrality[i]);
            }

            if (diff < EIGENVECTOR_TOLERANCE)
            {
                _logger.LogInformation($"Eigenvector converged after {iter + 1} iterations");
                break;
            }

            // Swap arrays
            (centrality, nextCentrality) = (nextCentrality, centrality);
        }

        // Normalize to 0-1 range
        double max = centrality.Max();
        if (max > 0)
        {
            for (int i = 0; i < n; i++)
            {
                centrality[i] /= max;
            }
        }

        return centrality;
    }

    private double[,] BuildAdjacencyMatrix(
        TradeNetwork network,
        Dictionary<string, int> nodeIndex,
        bool useWeighted)
    {
        int n = network.Nodes.Count;
        var adjacency = new double[n, n];

        // Initialize with infinity (no connection)
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                adjacency[i, j] = i == j ? 0 : double.PositiveInfinity;
            }
        }

        // Fill with edge weights
        foreach (var edge in network.Edges)
        {
            if (nodeIndex.TryGetValue(edge.SourceISO3, out var sourceIdx) &&
                nodeIndex.TryGetValue(edge.TargetISO3, out var targetIdx))
            {
                if (useWeighted)
                {
                    // Use inverse of log trade value as distance
                    // Higher trade = shorter distance
                    double logValue = Math.Log10(edge.TradeValue + 1);
                    double distance = logValue > 0 ? 1.0 / logValue : 1.0;
                    adjacency[sourceIdx, targetIdx] = Math.Min(adjacency[sourceIdx, targetIdx], distance);
                }
                else
                {
                    adjacency[sourceIdx, targetIdx] = 1.0;
                }
            }
        }

        return adjacency;
    }

    private (double[] distances, double[] pathCounts, List<int>[] predecessors) ComputeShortestPaths(
        double[,] adjacency,
        int source)
    {
        int n = adjacency.GetLength(0);
        var distances = new double[n];
        var pathCounts = new double[n];
        var predecessors = new List<int>[n];

        for (int i = 0; i < n; i++)
        {
            distances[i] = double.PositiveInfinity;
            pathCounts[i] = 0;
            predecessors[i] = new List<int>();
        }

        distances[source] = 0;
        pathCounts[source] = 1;

        // Dijkstra's algorithm with path counting
        var unvisited = new HashSet<int>(Enumerable.Range(0, n));

        while (unvisited.Count > 0)
        {
            // Find unvisited node with minimum distance
            int current = -1;
            double minDist = double.PositiveInfinity;

            foreach (var node in unvisited)
            {
                if (distances[node] < minDist)
                {
                    minDist = distances[node];
                    current = node;
                }
            }

            if (current == -1 || minDist == double.PositiveInfinity)
            {
                break;
            }

            unvisited.Remove(current);

            // Update neighbors
            for (int neighbor = 0; neighbor < n; neighbor++)
            {
                if (adjacency[current, neighbor] < double.PositiveInfinity)
                {
                    double altDistance = distances[current] + adjacency[current, neighbor];

                    if (altDistance < distances[neighbor])
                    {
                        // Found shorter path
                        distances[neighbor] = altDistance;
                        pathCounts[neighbor] = pathCounts[current];
                        predecessors[neighbor].Clear();
                        predecessors[neighbor].Add(current);
                    }
                    else if (Math.Abs(altDistance - distances[neighbor]) < 1e-10)
                    {
                        // Found equal length path
                        pathCounts[neighbor] += pathCounts[current];
                        predecessors[neighbor].Add(current);
                    }
                }
            }
        }

        return (distances, pathCounts, predecessors);
    }

    private double CalculateCompositeScore(CentralityMetrics metrics)
    {
        // Default weights: eigenvector 40%, degree 30%, betweenness 20%, closeness 10%
        return 0.4 * metrics.EigenvectorCentrality +
               0.3 * metrics.DegreeCentrality +
               0.2 * metrics.BetweennessCentrality +
               0.1 * metrics.ClosenessCentrality;
    }

    private void UpdateNetworkNodes(TradeNetwork network, List<CentralityMetrics> metrics)
    {
        var metricsDict = metrics.ToDictionary(m => m.ISO3);

        foreach (var node in network.Nodes)
        {
            if (metricsDict.TryGetValue(node.ISO3, out var metric))
            {
                node.InDegreeCentrality = metric.InDegreeCentrality;
                node.OutDegreeCentrality = metric.OutDegreeCentrality;
                node.BetweennessCentrality = metric.BetweennessCentrality;
                node.ClosenessCentrality = metric.ClosenessCentrality;
                node.EigenvectorCentrality = metric.EigenvectorCentrality;
            }
        }
    }
}
