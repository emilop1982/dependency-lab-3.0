using ResearchAutomation.Agents.Core.Agents.Base;
using ResearchAutomation.Agents.Models.Network;
using Microsoft.Extensions.Logging;

namespace ResearchAutomation.Agents.Core.Agents.NetworkAgents;

/// <summary>
/// Agent responsible for building directed trade networks from BACI flows
/// Constructs DiGraph at three levels: aggregate, by_product, by_technology
/// Creates NetworkNode and NetworkEdge objects from trade flows
/// NO MOCKS - Real network construction only
/// </summary>
public class TradeNetworkBuilderAgent : BaseAgent
{
    public override AgentType Type => AgentType.NetworkBuilder;

    public override IReadOnlyList<AgentCapability> Capabilities =>
        new List<AgentCapability>
        {
            AgentCapability.BuildNetworks
        };

    public TradeNetworkBuilderAgent(ILogger logger)
        : base(logger, "TradeNetworkBuilder")
    {
    }

    protected override async Task<AgentResult> ExecuteTaskAsync(AgentTask task, CancellationToken cancellationToken)
    {
        var startTime = DateTime.UtcNow;

        try
        {
            _logger.LogInformation("🕸️ TradeNetworkBuilderAgent starting network construction");

            // Extract parameters
            var flows = GetParameter<List<BACITradeFlow>>(task, "flows");
            var mappings = GetParameter<List<CountryMapping>>(task, "mappings");
            var classifications = GetParameter<Dictionary<string, LallCategory>>(task, "classifications");
            var analysisLevel = GetParameter<string>(task, "analysisLevel") ?? "aggregate";
            var year = GetParameter<int?>(task, "year");

            if (flows == null || !flows.Any())
            {
                return AgentResult.Failure(task.TaskId, AgentId, "No trade flows provided");
            }

            _logger.LogInformation($"Building network from {flows.Count:N0} trade flows");

            // Build the network
            var network = await BuildNetworkAsync(
                flows,
                mappings,
                classifications,
                analysisLevel,
                year,
                cancellationToken);

            _logger.LogInformation(
                $"✅ Network built: {network.Nodes.Count} nodes, {network.Edges.Count} edges");

            // Calculate basic statistics
            CalculateNetworkStatistics(network);

            // Create result
            var result = AgentResult.Success(task.TaskId, AgentId)
                .WithData("network", network)
                .WithData("nodeCount", network.Nodes.Count)
                .WithData("edgeCount", network.Edges.Count)
                .WithData("density", network.Density);

            result.Metadata["analysisLevel"] = analysisLevel;
            result.Metadata["year"] = year?.ToString() ?? "multiple";
            result.Metadata["duration"] = (DateTime.UtcNow - startTime).TotalSeconds.ToString("F3");

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error building trade network");
            return AgentResult.Failure(task.TaskId, AgentId, $"Network build failed: {ex.Message}", ex);
        }
    }

    private async Task<TradeNetwork> BuildNetworkAsync(
        List<BACITradeFlow> flows,
        List<CountryMapping>? mappings,
        Dictionary<string, LallCategory>? classifications,
        string analysisLevel,
        int? year,
        CancellationToken cancellationToken)
    {
        var network = new TradeNetwork
        {
            NetworkId = Guid.NewGuid().ToString(),
            Year = year ?? flows.Select(f => f.Year).Distinct().FirstOrDefault(),
            AnalysisLevel = ParseAnalysisLevel(analysisLevel),
            Nodes = new List<NetworkNode>(),
            Edges = new List<NetworkEdge>(),
            CentralityMetrics = new List<CentralityMetrics>(),
            StructuralPositions = new List<StructuralPosition>()
        };

        // Create mapping dictionaries for quick lookup
        // Use GroupBy to handle potential duplicate BACI codes
        var countryMappingDict = mappings?
            .GroupBy(m => m.BACICode)
            .ToDictionary(g => g.Key, g => g.First())
            ?? new Dictionary<int, CountryMapping>();

        // Step 1: Aggregate flows based on analysis level
        var aggregatedFlows = AggregateFlows(flows, network.AnalysisLevel, classifications);

        _logger.LogInformation($"Aggregated {flows.Count:N0} flows into {aggregatedFlows.Count:N0} edges");

        // Step 2: Create nodes from unique countries
        var uniqueCountries = flows
            .SelectMany(f => new[] { f.ExporterCode, f.ImporterCode })
            .Distinct()
            .ToList();

        foreach (var countryCode in uniqueCountries)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var node = CreateNode(countryCode, countryMappingDict, flows, network.Year);
            network.Nodes.Add(node);
        }

        _logger.LogInformation($"Created {network.Nodes.Count} nodes");

        // Step 3: Create edges from aggregated flows
        foreach (var flow in aggregatedFlows)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var edge = CreateEdge(flow, countryMappingDict, classifications);
            network.Edges.Add(edge);
        }

        _logger.LogInformation($"Created {network.Edges.Count} edges");

        return await Task.FromResult(network);
    }

    private NetworkAnalysisLevel ParseAnalysisLevel(string level)
    {
        return level.ToLowerInvariant() switch
        {
            "aggregate" => NetworkAnalysisLevel.Aggregate,
            "by_product" or "byproduct" => NetworkAnalysisLevel.ByProduct,
            "by_technology" or "bytechnology" => NetworkAnalysisLevel.ByTechnologyCategory,
            "by_hs2" or "byhs2" => NetworkAnalysisLevel.ByHS2Chapter,
            _ => NetworkAnalysisLevel.Aggregate
        };
    }

    private List<BACITradeFlow> AggregateFlows(
        List<BACITradeFlow> flows,
        NetworkAnalysisLevel level,
        Dictionary<string, LallCategory>? classifications)
    {
        switch (level)
        {
            case NetworkAnalysisLevel.Aggregate:
                return AggregateToCountryPairs(flows);

            case NetworkAnalysisLevel.ByProduct:
                return flows; // Keep at product level

            case NetworkAnalysisLevel.ByTechnologyCategory:
                return AggregateByTechnology(flows, classifications);

            case NetworkAnalysisLevel.ByHS2Chapter:
                return AggregateByHS2(flows);

            default:
                return AggregateToCountryPairs(flows);
        }
    }

    private List<BACITradeFlow> AggregateToCountryPairs(List<BACITradeFlow> flows)
    {
        return flows
            .GroupBy(f => new { f.Year, f.ExporterCode, f.ImporterCode })
            .Select(g => new BACITradeFlow
            {
                Year = g.Key.Year,
                ExporterCode = g.Key.ExporterCode,
                ImporterCode = g.Key.ImporterCode,
                ProductCode = "AGGREGATE",
                ValueUSD = g.Sum(f => f.ValueUSD),
                QuantityTons = g.Sum(f => f.QuantityTons ?? 0)
            })
            .ToList();
    }

    private List<BACITradeFlow> AggregateByTechnology(
        List<BACITradeFlow> flows,
        Dictionary<string, LallCategory>? classifications)
    {
        if (classifications == null)
        {
            _logger.LogWarning("No classifications provided, falling back to aggregate");
            return AggregateToCountryPairs(flows);
        }

        return flows
            .GroupBy(f => new
            {
                f.Year,
                f.ExporterCode,
                f.ImporterCode,
                Technology = classifications.TryGetValue(f.ProductCode, out var cat)
                    ? cat.ToString()
                    : GetLallFromHS2(f.ProductCode).ToString()
            })
            .Select(g => new BACITradeFlow
            {
                Year = g.Key.Year,
                ExporterCode = g.Key.ExporterCode,
                ImporterCode = g.Key.ImporterCode,
                ProductCode = g.Key.Technology,
                ValueUSD = g.Sum(f => f.ValueUSD),
                QuantityTons = g.Sum(f => f.QuantityTons ?? 0)
            })
            .ToList();
    }

    private List<BACITradeFlow> AggregateByHS2(List<BACITradeFlow> flows)
    {
        return flows
            .GroupBy(f => new
            {
                f.Year,
                f.ExporterCode,
                f.ImporterCode,
                HS2 = f.ProductCode.Length >= 2 ? f.ProductCode.Substring(0, 2) : f.ProductCode
            })
            .Select(g => new BACITradeFlow
            {
                Year = g.Key.Year,
                ExporterCode = g.Key.ExporterCode,
                ImporterCode = g.Key.ImporterCode,
                ProductCode = g.Key.HS2,
                ValueUSD = g.Sum(f => f.ValueUSD),
                QuantityTons = g.Sum(f => f.QuantityTons ?? 0)
            })
            .ToList();
    }

    private LallCategory GetLallFromHS2(string productCode)
    {
        if (productCode.Length < 2) return LallCategory.PrimaryProducts;

        var hs2 = productCode.Substring(0, 2);
        if (!int.TryParse(hs2, out var hs2Int)) return LallCategory.PrimaryProducts;

        return hs2Int switch
        {
            >= 1 and <= 27 => LallCategory.PrimaryProducts,
            >= 28 and <= 49 => LallCategory.ResourceBased,
            >= 50 and <= 67 => LallCategory.LowTechnology,
            >= 68 and <= 83 => LallCategory.MediumTechnology,
            >= 84 and <= 90 => LallCategory.HighTechnology,
            _ => LallCategory.LowTechnology
        };
    }

    private NetworkNode CreateNode(
        int countryCode,
        Dictionary<int, CountryMapping> mappings,
        List<BACITradeFlow> allFlows,
        int year)
    {
        var iso3 = mappings.TryGetValue(countryCode, out var mapping)
            ? mapping.ISO3
            : $"C{countryCode:D3}";

        // Calculate trade statistics for this node
        var exports = allFlows.Where(f => f.ExporterCode == countryCode).ToList();
        var imports = allFlows.Where(f => f.ImporterCode == countryCode).ToList();

        var node = new NetworkNode
        {
            ISO3 = iso3,
            Year = year,
            TotalExports = exports.Sum(f => f.ValueUSD),
            TotalImports = imports.Sum(f => f.ValueUSD),
            ExportPartners = exports.Select(f => f.ImporterCode).Distinct().Count(),
            ImportPartners = imports.Select(f => f.ExporterCode).Distinct().Count()
        };

        // Add macroeconomic data if available
        if (mapping != null)
        {
            node.GDP = mapping.GDP;
            node.FDI = mapping.FDI;
            node.SDI = mapping.SDI;
            node.GVC_Backward = mapping.GVC_Backward;
            node.Region = mapping.Region;
        }

        // Initialize centrality metrics (will be calculated by CentralityCalculatorAgent)
        node.InDegreeCentrality = 0;
        node.OutDegreeCentrality = 0;
        node.BetweennessCentrality = 0;
        node.ClosenessCentrality = 0;
        node.EigenvectorCentrality = 0;

        return node;
    }

    private NetworkEdge CreateEdge(
        BACITradeFlow flow,
        Dictionary<int, CountryMapping> mappings,
        Dictionary<string, LallCategory>? classifications)
    {
        var sourceISO3 = mappings.TryGetValue(flow.ExporterCode, out var sourceMapping)
            ? sourceMapping.ISO3
            : $"C{flow.ExporterCode:D3}";

        var targetISO3 = mappings.TryGetValue(flow.ImporterCode, out var targetMapping)
            ? targetMapping.ISO3
            : $"C{flow.ImporterCode:D3}";

        var edge = new NetworkEdge
        {
            SourceISO3 = sourceISO3,
            TargetISO3 = targetISO3,
            Year = flow.Year,
            TradeValue = flow.ValueUSD,
            ProductCount = 1  // Will be updated when aggregating multiple products
        };

        // Technology composition will be set by a separate agent
        // For now, just classify the flow type as unclassified
        edge.FlowType = StructuralFlowType.Unclassified;

        return edge;
    }

    private void CalculateNetworkStatistics(TradeNetwork network)
    {
        var nodeCount = network.Nodes.Count;
        var edgeCount = network.Edges.Count;

        // Density is calculated automatically by the TradeNetwork.Density property
        // No need to set it manually

        // Check if network is connected (simplified - just check if all nodes have at least one connection)
        var nodesWithConnections = network.Edges
            .SelectMany(e => new[] { e.SourceISO3, e.TargetISO3 })
            .Distinct()
            .Count();

        network.IsConnected = nodesWithConnections == nodeCount;

        _logger.LogInformation(
            $"Network stats - Density: {network.Density:F4}, Connected: {network.IsConnected}, " +
            $"Avg degree: {(nodeCount > 0 ? (double)edgeCount / nodeCount : 0):F2}");
    }
}
