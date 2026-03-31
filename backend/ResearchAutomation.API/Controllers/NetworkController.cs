using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ResearchAutomation.API.Models.DTOs.Common;
using ResearchAutomation.API.Models.DTOs.Network;
using ResearchAutomation.Agents.Core.Agents.Base;
using ResearchAutomation.Agents.Core.Agents.NetworkAgents;

namespace ResearchAutomation.API.Controllers;

/// <summary>
/// Controller for network analysis operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class NetworkController : ControllerBase
{
    private readonly TradeNetworkBuilderAgent _networkBuilder;
    private readonly CentralityCalculatorAgent _centralityCalculator;
    private readonly CommunityDetectionAgent _communityDetector;
    private readonly NetworkVisualizationAgent _visualizer;
    private readonly ILogger<NetworkController> _logger;

    public NetworkController(
        TradeNetworkBuilderAgent networkBuilder,
        CentralityCalculatorAgent centralityCalculator,
        CommunityDetectionAgent communityDetector,
        NetworkVisualizationAgent visualizer,
        ILogger<NetworkController> logger)
    {
        _networkBuilder = networkBuilder;
        _centralityCalculator = centralityCalculator;
        _communityDetector = communityDetector;
        _visualizer = visualizer;
        _logger = logger;
    }

    /// <summary>
    /// Build a trade network from BACI data
    /// </summary>
    /// <param name="request">Network build parameters</param>
    /// <returns>Network information and metrics</returns>
    /// <response code="200">Network built successfully</response>
    /// <response code="400">Invalid request parameters</response>
    /// <response code="500">Internal server error</response>
    [HttpPost("build")]
    [ProducesResponseType(typeof(NetworkBuildResponse), 200)]
    [ProducesResponseType(typeof(ErrorResponse), 400)]
    [ProducesResponseType(typeof(ErrorResponse), 500)]
    public async Task<ActionResult<NetworkBuildResponse>> BuildNetwork(
        [FromBody] NetworkBuildRequest request)
    {
        try
        {
            _logger.LogInformation("Building network with {Years} years", request.Years.Length);

            // Validate data file exists
            if (!System.IO.File.Exists(request.DataFilePath))
            {
                return BadRequest(new ErrorResponse(
                    "FileNotFound",
                    $"Data file not found: {request.DataFilePath}",
                    "Please provide a valid path to a BACI CSV file"));
            }

            // Create output directory if it doesn't exist
            if (!Directory.Exists(request.OutputDirectory))
            {
                Directory.CreateDirectory(request.OutputDirectory);
            }

            // Build network using agent
            var networkId = Guid.NewGuid().ToString();
            var startTime = DateTime.UtcNow;

            var task = new AgentTask($"build-network-{networkId}", AgentCapability.BuildNetworks)
                .WithParameter("dataFilePath", request.DataFilePath)
                .WithParameter("years", request.Years)
                .WithParameter("countries", request.Countries ?? Array.Empty<string>())
                .WithParameter("techCategories", request.TechCategories ?? Array.Empty<string>())
                .WithParameter("isDirected", request.IsDirected)
                .WithParameter("minTradeValue", request.MinTradeValue)
                .WithParameter("outputDirectory", request.OutputDirectory);

            var result = await _networkBuilder.ExecuteAsync(task);

            if (!result.IsSuccess)
            {
                _logger.LogError("Network build failed: {Error}", result.Error?.Message);
                return StatusCode(500, new ErrorResponse(
                    "NetworkBuildFailed",
                    "Failed to build network",
                    result.Error?.Message));
            }

            var duration = DateTime.UtcNow - startTime;

            // Extract results from agent
            var nodeCount = result.GetData<int>("nodeCount");
            var edgeCount = result.GetData<int>("edgeCount");
            var totalTradeValue = result.GetData<double>("totalTradeValue");
            var density = result.GetData<double>("density");

            var response = new NetworkBuildResponse
            {
                NetworkId = networkId,
                NetworkName = request.NetworkName ?? $"Network-{string.Join("-", request.Years)}",
                NodeCount = nodeCount,
                EdgeCount = edgeCount,
                TotalTradeValue = totalTradeValue,
                Density = density,
                Years = request.Years,
                IsDirected = request.IsDirected,
                Duration = duration,
                Message = $"Successfully built network with {nodeCount} nodes and {edgeCount} edges"
            };

            // Add file paths if available
            if (result.Data.ContainsKey("edgeListPath"))
            {
                response.Files.EdgeListPath = result.GetData<string>("edgeListPath");
            }
            if (result.Data.ContainsKey("nodeAttributesPath"))
            {
                response.Files.NodeAttributesPath = result.GetData<string>("nodeAttributesPath");
            }

            _logger.LogInformation("Network {NetworkId} built successfully: {Nodes} nodes, {Edges} edges",
                networkId, nodeCount, edgeCount);

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error building network");
            return StatusCode(500, new ErrorResponse(
                "InternalError",
                "An unexpected error occurred while building the network",
                ex.Message));
        }
    }

    /// <summary>
    /// Calculate centrality measures for a network
    /// </summary>
    /// <param name="request">Centrality calculation parameters</param>
    /// <returns>Centrality scores for all nodes</returns>
    /// <response code="200">Centrality calculated successfully</response>
    /// <response code="400">Invalid request parameters</response>
    /// <response code="404">Network not found</response>
    /// <response code="500">Internal server error</response>
    [HttpPost("centrality")]
    [ProducesResponseType(typeof(CentralityResponse), 200)]
    [ProducesResponseType(typeof(ErrorResponse), 400)]
    [ProducesResponseType(typeof(ErrorResponse), 404)]
    [ProducesResponseType(typeof(ErrorResponse), 500)]
    public async Task<ActionResult<CentralityResponse>> CalculateCentrality(
        [FromBody] CentralityRequest request)
    {
        try
        {
            _logger.LogInformation("Calculating centrality for network {NetworkId}", request.NetworkId);

            var startTime = DateTime.UtcNow;

            // TODO: Load network from storage using NetworkId
            // For now, we'll assume the network data is available

            var task = new AgentTask($"centrality-{request.NetworkId}", AgentCapability.CalculateCentrality)
                .WithParameter("networkId", request.NetworkId)
                .WithParameter("measures", request.Measures.Select(m => m.ToString()).ToArray())
                .WithParameter("normalize", request.Normalize)
                .WithParameter("outputDirectory", request.OutputDirectory ?? "");

            var result = await _centralityCalculator.ExecuteAsync(task);

            if (!result.IsSuccess)
            {
                _logger.LogError("Centrality calculation failed: {Error}", result.Error?.Message);
                return StatusCode(500, new ErrorResponse(
                    "CentralityCalculationFailed",
                    "Failed to calculate centrality",
                    result.Error?.Message));
            }

            var duration = DateTime.UtcNow - startTime;

            // Extract centrality results
            var centralities = result.GetData<Dictionary<string, CountryCentrality[]>>("centralities");
            var topCountries = result.GetData<CountryCentrality[]>("topCountries");

            var response = new CentralityResponse
            {
                NetworkId = request.NetworkId,
                Centralities = centralities ?? new Dictionary<string, CountryCentrality[]>(),
                TopCountries = topCountries ?? Array.Empty<CountryCentrality>(),
                Duration = duration,
                Message = $"Successfully calculated {request.Measures.Length} centrality measure(s)"
            };

            // Add statistics if available
            if (result.Data.ContainsKey("statistics"))
            {
                response.Statistics = result.GetData<Dictionary<string, CentralityStats>>("statistics")
                    ?? new Dictionary<string, CentralityStats>();
            }

            _logger.LogInformation("Centrality calculated for network {NetworkId} in {Duration}ms",
                request.NetworkId, duration.TotalMilliseconds);

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculating centrality");
            return StatusCode(500, new ErrorResponse(
                "InternalError",
                "An unexpected error occurred while calculating centrality",
                ex.Message));
        }
    }

    /// <summary>
    /// Detect communities in a network
    /// </summary>
    /// <param name="request">Community detection parameters</param>
    /// <returns>Detected communities and modularity score</returns>
    /// <response code="200">Communities detected successfully</response>
    /// <response code="400">Invalid request parameters</response>
    /// <response code="404">Network not found</response>
    /// <response code="500">Internal server error</response>
    [HttpPost("communities")]
    [ProducesResponseType(typeof(CommunityResponse), 200)]
    [ProducesResponseType(typeof(ErrorResponse), 400)]
    [ProducesResponseType(typeof(ErrorResponse), 404)]
    [ProducesResponseType(typeof(ErrorResponse), 500)]
    public async Task<ActionResult<CommunityResponse>> DetectCommunities(
        [FromBody] CommunityRequest request)
    {
        try
        {
            _logger.LogInformation("Detecting communities for network {NetworkId} using {Algorithm}",
                request.NetworkId, request.Algorithm);

            var startTime = DateTime.UtcNow;

            var task = new AgentTask($"community-{request.NetworkId}", AgentCapability.DetectCommunities)
                .WithParameter("networkId", request.NetworkId)
                .WithParameter("algorithm", request.Algorithm.ToString())
                .WithParameter("resolution", request.Resolution)
                .WithParameter("maxIterations", request.MaxIterations)
                .WithParameter("outputDirectory", request.OutputDirectory ?? "");

            var result = await _communityDetector.ExecuteAsync(task);

            if (!result.IsSuccess)
            {
                _logger.LogError("Community detection failed: {Error}", result.Error?.Message);
                return StatusCode(500, new ErrorResponse(
                    "CommunityDetectionFailed",
                    "Failed to detect communities",
                    result.Error?.Message));
            }

            var duration = DateTime.UtcNow - startTime;

            // Extract community results
            var communityCount = result.GetData<int>("communityCount");
            var modularity = result.GetData<double>("modularity");
            var iterations = result.GetData<int>("iterations");
            var communities = result.GetData<Community[]>("communities");
            var countryCommunities = result.GetData<Dictionary<string, int>>("countryCommunities");

            var response = new CommunityResponse
            {
                NetworkId = request.NetworkId,
                Algorithm = request.Algorithm.ToString(),
                CommunityCount = communityCount,
                Modularity = modularity,
                Iterations = iterations,
                Communities = communities ?? Array.Empty<Community>(),
                CountryCommunities = countryCommunities ?? new Dictionary<string, int>(),
                Duration = duration,
                Message = $"Successfully detected {communityCount} communities with modularity {modularity:F4}"
            };

            _logger.LogInformation("Detected {CommunityCount} communities for network {NetworkId} in {Iterations} iterations",
                communityCount, request.NetworkId, iterations);

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error detecting communities");
            return StatusCode(500, new ErrorResponse(
                "InternalError",
                "An unexpected error occurred while detecting communities",
                ex.Message));
        }
    }

    /// <summary>
    /// Get network information by ID
    /// </summary>
    /// <param name="id">Network ID</param>
    /// <returns>Network metadata</returns>
    /// <response code="200">Network found</response>
    /// <response code="404">Network not found</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(NetworkBuildResponse), 200)]
    [ProducesResponseType(typeof(ErrorResponse), 404)]
    public ActionResult<NetworkBuildResponse> GetNetworkInfo(string id)
    {
        try
        {
            // TODO: Implement network storage and retrieval
            _logger.LogInformation("Retrieving network {NetworkId}", id);

            return NotFound(new ErrorResponse(
                "NotImplemented",
                "Network retrieval not yet implemented",
                "This endpoint will be available in a future update"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving network");
            return StatusCode(500, new ErrorResponse(
                "InternalError",
                "An unexpected error occurred",
                ex.Message));
        }
    }

    /// <summary>
    /// Visualize a network
    /// </summary>
    /// <param name="id">Network ID</param>
    /// <param name="format">Output format (html, cytoscape, gephi)</param>
    /// <returns>Visualization file or HTML</returns>
    /// <response code="200">Visualization generated successfully</response>
    /// <response code="400">Invalid format</response>
    /// <response code="404">Network not found</response>
    [HttpGet("{id}/visualize")]
    [ProducesResponseType(typeof(string), 200)]
    [ProducesResponseType(typeof(ErrorResponse), 400)]
    [ProducesResponseType(typeof(ErrorResponse), 404)]
    public async Task<ActionResult<string>> VisualizeNetwork(
        string id,
        [FromQuery] string format = "html")
    {
        try
        {
            _logger.LogInformation("Visualizing network {NetworkId} in {Format} format", id, format);

            var validFormats = new[] { "html", "cytoscape", "gephi" };
            if (!validFormats.Contains(format.ToLower()))
            {
                return BadRequest(new ErrorResponse(
                    "InvalidFormat",
                    $"Invalid format: {format}",
                    $"Supported formats: {string.Join(", ", validFormats)}"));
            }

            // TODO: Implement visualization
            return NotFound(new ErrorResponse(
                "NotImplemented",
                "Network visualization not yet implemented",
                "This endpoint will be available in a future update"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error visualizing network");
            return StatusCode(500, new ErrorResponse(
                "InternalError",
                "An unexpected error occurred",
                ex.Message));
        }
    }

    /// <summary>
    /// List all available networks
    /// </summary>
    /// <returns>List of network IDs and basic info</returns>
    /// <response code="200">List retrieved successfully</response>
    [HttpGet("list")]
    [ProducesResponseType(typeof(string[]), 200)]
    public ActionResult<string[]> ListNetworks()
    {
        try
        {
            _logger.LogInformation("Listing available networks");

            // TODO: Implement network listing
            return Ok(Array.Empty<string>());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing networks");
            return StatusCode(500, new ErrorResponse(
                "InternalError",
                "An unexpected error occurred",
                ex.Message));
        }
    }

    /// <summary>
    /// Build and visualize a trade network from BACI data in one step
    /// Returns Cytoscape.js compatible JSON for immediate visualization
    /// </summary>
    /// <param name="year">Year for the network (1995-2023)</param>
    /// <param name="minTradeValue">Minimum trade value in thousands USD (default: 100000 = 100M USD)</param>
    /// <param name="topCountries">Number of top countries to include (default: 50)</param>
    /// <param name="techCategory">Technology category: all, primary, resource, lowtech, medtech, hightech</param>
    /// <returns>Cytoscape.js JSON with nodes and edges</returns>
    [HttpGet("build-cytoscape")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(typeof(ErrorResponse), 400)]
    [ProducesResponseType(typeof(ErrorResponse), 500)]
    public async Task<ActionResult<object>> BuildCytoscapeNetwork(
        [FromQuery] int year = 2020,
        [FromQuery] double minTradeValue = 100000,
        [FromQuery] int topCountries = 50,
        [FromQuery] string techCategory = "all")
    {
        try
        {
            _logger.LogInformation("Building Cytoscape network for year {Year}, min trade: {MinTrade}K USD, top {TopCountries} countries, tech: {Tech}",
                year, minTradeValue, topCountries, techCategory);

            var startTime = DateTime.UtcNow;

            // Construct BACI file path
            var baciPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "..", "..", "Data", "baci", "raw",
                $"BACI_HS92_Y{year}_V202501.csv");

            if (!System.IO.File.Exists(baciPath))
            {
                return BadRequest(new ErrorResponse(
                    "FileNotFound",
                    $"BACI data for year {year} not found",
                    $"Available years: 1995-2023"));
            }

            // Lall technology classification function based on HS2 codes
            Func<string, string> classifyProduct = (productCode) =>
            {
                if (productCode.Length < 2) return "unknown";
                int hs2 = int.Parse(productCode.Substring(0, 2));
                if (hs2 >= 1 && hs2 <= 27) return "primary";
                if (hs2 >= 28 && hs2 <= 49) return "resource";
                if (hs2 >= 50 && hs2 <= 67) return "lowtech";
                if (hs2 >= 84 && hs2 <= 90) return "hightech"; // Electronics, machinery, instruments
                if (hs2 >= 68 && hs2 <= 83) return "medtech";
                if (hs2 >= 91 && hs2 <= 97) return "medtech";
                return "medtech";
            };

            // Parse BACI CSV and aggregate by country pairs
            var tradeFlows = new Dictionary<(int exporter, int importer), double>();
            var countryExports = new Dictionary<int, double>();
            var countryImports = new Dictionary<int, double>();
            var countryOutDegree = new Dictionary<int, HashSet<int>>();
            var countryInDegree = new Dictionary<int, HashSet<int>>();

            using (var reader = new StreamReader(baciPath))
            {
                // Skip header
                await reader.ReadLineAsync();

                string? line;
                int lineCount = 0;
                int includedCount = 0;
                while ((line = await reader.ReadLineAsync()) != null)
                {
                    lineCount++;
                    var parts = line.Split(',');
                    if (parts.Length >= 5)
                    {
                        var exporter = int.Parse(parts[1]);
                        var importer = int.Parse(parts[2]);
                        var productCode = parts[3];
                        var value = double.Parse(parts[4], System.Globalization.CultureInfo.InvariantCulture);

                        // Filter by technology category if specified
                        if (techCategory != "all")
                        {
                            var productCategory = classifyProduct(productCode);
                            if (productCategory != techCategory)
                                continue;
                        }

                        includedCount++;
                        var key = (exporter, importer);
                        if (!tradeFlows.ContainsKey(key))
                            tradeFlows[key] = 0;
                        tradeFlows[key] += value;

                        // Track exports and imports separately
                        if (!countryExports.ContainsKey(exporter))
                            countryExports[exporter] = 0;
                        countryExports[exporter] += value;

                        if (!countryImports.ContainsKey(importer))
                            countryImports[importer] = 0;
                        countryImports[importer] += value;

                        // Track degree (unique partners)
                        if (!countryOutDegree.ContainsKey(exporter))
                            countryOutDegree[exporter] = new HashSet<int>();
                        countryOutDegree[exporter].Add(importer);

                        if (!countryInDegree.ContainsKey(importer))
                            countryInDegree[importer] = new HashSet<int>();
                        countryInDegree[importer].Add(exporter);
                    }
                }
                _logger.LogInformation("Parsed {LineCount} flows, included {IncludedCount} for category {Tech}",
                    lineCount, includedCount, techCategory);
            }

            // Get all countries that have trade data
            var allCountries = countryExports.Keys.Union(countryImports.Keys).ToHashSet();

            // Calculate total trade for each country
            var countryTotalTrade = new Dictionary<int, double>();
            foreach (var country in allCountries)
            {
                countryTotalTrade[country] =
                    countryExports.GetValueOrDefault(country, 0) +
                    countryImports.GetValueOrDefault(country, 0);
            }

            // Select top N countries by total trade
            var topCountryCodes = countryTotalTrade
                .OrderByDescending(kv => kv.Value)
                .Take(topCountries)
                .Select(kv => kv.Key)
                .ToHashSet();

            // Load country mapping (BACI code to ISO3) from diccionario_codigos_compl.csv
            var countryMappingPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "..", "..", "Data", "baci", "raw",
                "diccionario_codigos_compl.csv");

            var codeToName = new Dictionary<int, string>();
            var codeToISO3 = new Dictionary<int, string>();
            var codeToRegion = new Dictionary<int, string>();

            if (System.IO.File.Exists(countryMappingPath))
            {
                using var mapReader = new StreamReader(countryMappingPath);
                await mapReader.ReadLineAsync(); // skip header: country_code,country_name,country_iso2,country_iso3,region
                string? mapLine;
                while ((mapLine = await mapReader.ReadLineAsync()) != null)
                {
                    var parts = mapLine.Split(',');
                    if (parts.Length >= 4 && int.TryParse(parts[0], out int code))
                    {
                        var name = parts[1].Trim('"');
                        var iso3 = parts[3].Trim('"');
                        var region = parts.Length >= 5 ? parts[4].Trim('"') : "NA";
                        codeToName[code] = name;
                        codeToISO3[code] = iso3;
                        codeToRegion[code] = region;
                    }
                }
                _logger.LogInformation("Loaded {Count} country mappings", codeToISO3.Count);
            }
            else
            {
                _logger.LogWarning("Country mapping file not found: {Path}", countryMappingPath);
            }

            // Calculate centrality metrics for top countries
            int n = topCountryCodes.Count;
            var centralities = new Dictionary<int, (double inDegree, double outDegree, double totalDegree, double betweenness)>();

            // Calculate degree centrality (normalized by n-1)
            double maxInDegree = 0, maxOutDegree = 0, maxTotalDegree = 0;
            foreach (var countryCode in topCountryCodes)
            {
                // Only count connections within top countries
                int inDeg = countryInDegree.GetValueOrDefault(countryCode, new HashSet<int>())
                    .Count(c => topCountryCodes.Contains(c));
                int outDeg = countryOutDegree.GetValueOrDefault(countryCode, new HashSet<int>())
                    .Count(c => topCountryCodes.Contains(c));

                double inDegNorm = n > 1 ? (double)inDeg / (n - 1) : 0;
                double outDegNorm = n > 1 ? (double)outDeg / (n - 1) : 0;
                double totalDegNorm = (inDegNorm + outDegNorm) / 2;

                centralities[countryCode] = (inDegNorm, outDegNorm, totalDegNorm, 0);

                if (inDegNorm > maxInDegree) maxInDegree = inDegNorm;
                if (outDegNorm > maxOutDegree) maxOutDegree = outDegNorm;
                if (totalDegNorm > maxTotalDegree) maxTotalDegree = totalDegNorm;
            }

            // Calculate betweenness centrality (simplified - based on being on shortest paths)
            // For weighted network: sum of trade flows through each country
            var flowThrough = new Dictionary<int, double>();
            foreach (var countryCode in topCountryCodes)
            {
                flowThrough[countryCode] = 0;
            }

            // For each pair of countries, see which intermediaries they both trade with
            foreach (var countryCode in topCountryCodes)
            {
                // Count how many pairs this country is "between" (both imports from and exports to)
                var importPartners = countryInDegree.GetValueOrDefault(countryCode, new HashSet<int>())
                    .Where(c => topCountryCodes.Contains(c)).ToHashSet();
                var exportPartners = countryOutDegree.GetValueOrDefault(countryCode, new HashSet<int>())
                    .Where(c => topCountryCodes.Contains(c)).ToHashSet();

                // Betweenness approximation: product of in and out connections
                flowThrough[countryCode] = importPartners.Count * exportPartners.Count;
            }

            double maxBetweenness = flowThrough.Values.Max();
            foreach (var countryCode in topCountryCodes)
            {
                var (inDeg, outDeg, totalDeg, _) = centralities[countryCode];
                double betweennessNorm = maxBetweenness > 0 ? flowThrough[countryCode] / maxBetweenness : 0;
                centralities[countryCode] = (inDeg, outDeg, totalDeg, betweennessNorm);
            }

            // Calculate Eigenvector Centrality (importance by association)
            // A country is important if it trades with important countries
            var eigenvectorCentrality = CalculateEigenvectorCentrality(tradeFlows, topCountryCodes.ToList(), maxIterations: 100);

            // Calculate PageRank (adapted for trade networks)
            // Weighted by trade volume - importance based on incoming trade from important countries
            var pageRank = CalculatePageRank(tradeFlows, topCountryCodes.ToList(), dampingFactor: 0.85, maxIterations: 100);

            // Detect communities using Louvain algorithm
            // Groups countries into trade communities based on network structure
            var communities = DetectCommunities(tradeFlows, topCountryCodes.ToList(), maxIterations: 10);

            // Calculate HITS algorithm (Hubs and Authorities)
            // Hub score: measures importance as importer (linking to important exporters)
            // Authority score: measures importance as exporter (being linked by important importers)
            var (hubScores, authorityScores) = CalculateHITS(tradeFlows, topCountryCodes.ToList(), maxIterations: 50);

            // Detect network motifs (structural patterns)
            var networkMotifs = DetectNetworkMotifs(tradeFlows, topCountryCodes.ToList(), codeToName);

            // Classify structural positions based on composite centrality
            // Enhanced composite: 0.3*Degree + 0.25*Betweenness + 0.25*Eigenvector + 0.15*PageRank + 0.05*TradeVolume
            var compositeCentrality = new Dictionary<int, double>();
            double maxTrade = topCountryCodes.Max(c => countryTotalTrade[c]);

            foreach (var countryCode in topCountryCodes)
            {
                var (_, _, totalDeg, betweenness) = centralities[countryCode];
                double tradeNorm = countryTotalTrade[countryCode] / maxTrade;
                double eigen = eigenvectorCentrality.GetValueOrDefault(countryCode, 0);
                double pr = pageRank.GetValueOrDefault(countryCode, 0);

                // Enhanced composite formula
                compositeCentrality[countryCode] =
                    0.30 * totalDeg +
                    0.25 * betweenness +
                    0.25 * eigen +
                    0.15 * pr +
                    0.05 * tradeNorm;
            }

            // Classify into Center (top 20%), Semi-periphery (middle 40%), Periphery (bottom 40%)
            var sortedByComposite = compositeCentrality.OrderByDescending(kv => kv.Value).ToList();
            var structuralPositions = new Dictionary<int, string>();
            int centerThreshold = (int)Math.Ceiling(n * 0.2);
            int semiPeripheryThreshold = (int)Math.Ceiling(n * 0.6);

            for (int i = 0; i < sortedByComposite.Count; i++)
            {
                var countryCode = sortedByComposite[i].Key;
                if (i < centerThreshold)
                    structuralPositions[countryCode] = "center";
                else if (i < semiPeripheryThreshold)
                    structuralPositions[countryCode] = "semi-periphery";
                else
                    structuralPositions[countryCode] = "periphery";
            }

            // Build Cytoscape nodes
            var cytoscapeNodes = new List<object>();
            var nodeIndices = new Dictionary<int, int>();
            int nodeIndex = 0;

            foreach (var countryCode in topCountryCodes)
            {
                var iso3 = codeToISO3.GetValueOrDefault(countryCode, $"C{countryCode}");
                var name = codeToName.GetValueOrDefault(countryCode, $"Country {countryCode}");
                var region = codeToRegion.GetValueOrDefault(countryCode, "NA");
                var totalTrade = countryTotalTrade[countryCode];
                var exports = countryExports.GetValueOrDefault(countryCode, 0);
                var imports = countryImports.GetValueOrDefault(countryCode, 0);
                var (inDegCent, outDegCent, totalDegCent, betweennessCent) = centralities[countryCode];
                var eigenCent = eigenvectorCentrality.GetValueOrDefault(countryCode, 0);
                var prCent = pageRank.GetValueOrDefault(countryCode, 0);
                var structPos = structuralPositions[countryCode];
                var compCent = compositeCentrality[countryCode];
                var communityId = communities.GetValueOrDefault(countryCode, 0);
                var hubScore = hubScores.GetValueOrDefault(countryCode, 0);
                var authorityScore = authorityScores.GetValueOrDefault(countryCode, 0);

                cytoscapeNodes.Add(new
                {
                    data = new
                    {
                        id = iso3,
                        label = iso3,
                        name = name,
                        baciCode = countryCode,
                        region = region,
                        totalTrade = totalTrade,
                        exports = exports,
                        imports = imports,
                        tradeBalance = exports - imports,
                        inDegreeCentrality = Math.Round(inDegCent, 4),
                        outDegreeCentrality = Math.Round(outDegCent, 4),
                        degreeCentrality = Math.Round(totalDegCent, 4),
                        betweennessCentrality = Math.Round(betweennessCent, 4),
                        eigenvectorCentrality = Math.Round(eigenCent, 4),
                        pageRankCentrality = Math.Round(prCent, 4),
                        compositeCentrality = Math.Round(compCent, 4),
                        structuralPosition = structPos,
                        communityId = communityId,
                        hubScore = Math.Round(hubScore, 4),
                        authorityScore = Math.Round(authorityScore, 4),
                        // Size based on composite centrality with power scaling for better differentiation
                        // Center nodes: 60-100, Semi-periphery: 35-60, Periphery: 20-35
                        size = 20 + Math.Pow(compCent, 0.7) * 80
                    }
                });
                nodeIndices[countryCode] = nodeIndex++;
            }

            // Build Cytoscape edges (only between top countries, above threshold)
            var cytoscapeEdges = new List<object>();
            double maxTradeValue = 0;

            foreach (var kvp in tradeFlows)
            {
                var (exporter, importer) = kvp.Key;
                var value = kvp.Value;

                // Only include edges between top countries and above threshold
                if (topCountryCodes.Contains(exporter) &&
                    topCountryCodes.Contains(importer) &&
                    value >= minTradeValue)
                {
                    var sourceISO3 = codeToISO3.GetValueOrDefault(exporter, $"C{exporter}");
                    var targetISO3 = codeToISO3.GetValueOrDefault(importer, $"C{importer}");

                    cytoscapeEdges.Add(new
                    {
                        data = new
                        {
                            id = $"{sourceISO3}-{targetISO3}",
                            source = sourceISO3,
                            target = targetISO3,
                            weight = value,
                            // Width based on log of trade value
                            width = Math.Max(1, Math.Log10(value + 1) - 3)
                        }
                    });

                    if (value > maxTradeValue) maxTradeValue = value;
                }
            }

            var duration = DateTime.UtcNow - startTime;

            _logger.LogInformation("Built Cytoscape network: {Nodes} nodes, {Edges} edges in {Duration}ms",
                cytoscapeNodes.Count, cytoscapeEdges.Count, duration.TotalMilliseconds);

            return Ok(new
            {
                success = true,
                data = new
                {
                    networkId = Guid.NewGuid().ToString(),
                    year = year,
                    techCategory = techCategory,
                    nodeCount = cytoscapeNodes.Count,
                    edgeCount = cytoscapeEdges.Count,
                    minTradeThreshold = minTradeValue,
                    maxTradeValue = maxTradeValue,
                    duration = duration.TotalMilliseconds,
                    structuralSummary = new
                    {
                        center = structuralPositions.Count(kv => kv.Value == "center"),
                        semiPeriphery = structuralPositions.Count(kv => kv.Value == "semi-periphery"),
                        periphery = structuralPositions.Count(kv => kv.Value == "periphery")
                    },
                    motifs = networkMotifs,
                    elements = new
                    {
                        nodes = cytoscapeNodes,
                        edges = cytoscapeEdges
                    },
                    style = new object[]
                    {
                        // Base node style
                        new Dictionary<string, object>
                        {
                            ["selector"] = "node",
                            ["style"] = new Dictionary<string, object>
                            {
                                ["label"] = "data(label)",
                                ["width"] = "data(size)",
                                ["height"] = "data(size)",
                                ["background-color"] = "#888",
                                ["color"] = "#fff",
                                ["font-size"] = "12px",
                                ["font-weight"] = "bold",
                                ["text-valign"] = "center",
                                ["text-halign"] = "center",
                                ["border-width"] = 2,
                                ["border-color"] = "#555"
                            }
                        },
                        // Center countries - Blue
                        new Dictionary<string, object>
                        {
                            ["selector"] = "node[structuralPosition = 'center']",
                            ["style"] = new Dictionary<string, object>
                            {
                                ["background-color"] = "#2563EB",
                                ["border-color"] = "#1E40AF"
                            }
                        },
                        // Semi-periphery countries - Green
                        new Dictionary<string, object>
                        {
                            ["selector"] = "node[structuralPosition = 'semi-periphery']",
                            ["style"] = new Dictionary<string, object>
                            {
                                ["background-color"] = "#16A34A",
                                ["border-color"] = "#166534"
                            }
                        },
                        // Periphery countries - Orange
                        new Dictionary<string, object>
                        {
                            ["selector"] = "node[structuralPosition = 'periphery']",
                            ["style"] = new Dictionary<string, object>
                            {
                                ["background-color"] = "#EA580C",
                                ["border-color"] = "#C2410C"
                            }
                        },
                        // Edge style with arrows
                        new Dictionary<string, object>
                        {
                            ["selector"] = "edge",
                            ["style"] = new Dictionary<string, object>
                            {
                                ["width"] = "data(width)",
                                ["line-color"] = "#94A3B8",
                                ["target-arrow-color"] = "#64748B",
                                ["target-arrow-shape"] = "triangle",
                                ["curve-style"] = "bezier",
                                ["opacity"] = 0.5,
                                ["arrow-scale"] = 1.2
                            }
                        }
                    },
                    layout = new
                    {
                        name = "cose",
                        animate = false,
                        nodeRepulsion = 10000,
                        idealEdgeLength = 120,
                        edgeElasticity = 80,
                        gravity = 0.3,
                        numIter = 1500,
                        coolingFactor = 0.95
                    }
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error building Cytoscape network");
            return StatusCode(500, new ErrorResponse(
                "InternalError",
                "An unexpected error occurred while building the network",
                ex.Message));
        }
    }

    /// <summary>
    /// Calculates Eigenvector Centrality using the power iteration method.
    /// A country is important if it trades with other important countries.
    /// Measures importance by association with other central nodes.
    /// </summary>
    private Dictionary<int, double> CalculateEigenvectorCentrality(
        Dictionary<(int, int), double> tradeFlows,
        List<int> countryCodes,
        int maxIterations = 100,
        double tolerance = 1e-6)
    {
        var n = countryCodes.Count;
        var eigenVector = new Dictionary<int, double>();
        var newEigenVector = new Dictionary<int, double>();

        // Initialize with equal values
        foreach (var code in countryCodes)
        {
            eigenVector[code] = 1.0 / Math.Sqrt(n);
        }

        // Build weighted adjacency matrix (as dictionary for sparse representation)
        var adjacency = new Dictionary<(int, int), double>();
        double maxWeight = 0;

        foreach (var kvp in tradeFlows)
        {
            var (exporter, importer) = kvp.Key;
            if (countryCodes.Contains(exporter) && countryCodes.Contains(importer))
            {
                var weight = kvp.Value;
                maxWeight = Math.Max(maxWeight, weight);

                // Undirected: both directions contribute to centrality
                adjacency[(exporter, importer)] = weight;
                adjacency[(importer, exporter)] = weight;
            }
        }

        // Normalize weights
        if (maxWeight > 0)
        {
            var keys = adjacency.Keys.ToList();
            foreach (var key in keys)
            {
                adjacency[key] /= maxWeight;
            }
        }

        // Power iteration
        for (int iter = 0; iter < maxIterations; iter++)
        {
            // Calculate new eigenvector: Ax = λx
            foreach (var code in countryCodes)
            {
                double sum = 0;
                foreach (var neighbor in countryCodes)
                {
                    if (adjacency.ContainsKey((code, neighbor)))
                    {
                        sum += adjacency[(code, neighbor)] * eigenVector[neighbor];
                    }
                }
                newEigenVector[code] = sum;
            }

            // Normalize (L2 norm)
            double norm = Math.Sqrt(newEigenVector.Values.Sum(v => v * v));
            if (norm > 0)
            {
                var codes = newEigenVector.Keys.ToList();
                foreach (var code in codes)
                {
                    newEigenVector[code] /= norm;
                }
            }

            // Check convergence
            double diff = countryCodes.Sum(c =>
                Math.Abs(newEigenVector[c] - eigenVector[c]));

            if (diff < tolerance)
            {
                _logger.LogInformation($"Eigenvector centrality converged in {iter + 1} iterations");
                break;
            }

            // Update for next iteration
            eigenVector = new Dictionary<int, double>(newEigenVector);
        }

        // Normalize to [0, 1] range for consistency with other metrics
        double maxEigen = newEigenVector.Values.Max();
        if (maxEigen > 0)
        {
            var codes = newEigenVector.Keys.ToList();
            foreach (var code in codes)
            {
                newEigenVector[code] /= maxEigen;
            }
        }

        return newEigenVector;
    }

    /// <summary>
    /// Calculates PageRank centrality adapted for trade networks.
    /// Measures importance based on incoming trade from important partners.
    /// Higher PageRank = receives trade from countries that themselves have high PageRank.
    /// </summary>
    private Dictionary<int, double> CalculatePageRank(
        Dictionary<(int, int), double> tradeFlows,
        List<int> countryCodes,
        double dampingFactor = 0.85,
        int maxIterations = 100,
        double tolerance = 1e-6)
    {
        var n = countryCodes.Count;
        var pageRank = new Dictionary<int, double>();
        var newPageRank = new Dictionary<int, double>();

        // Initialize with equal probability
        foreach (var code in countryCodes)
        {
            pageRank[code] = 1.0 / n;
        }

        // Calculate out-degree (weighted by trade volume)
        var outDegree = new Dictionary<int, double>();
        foreach (var code in countryCodes)
        {
            outDegree[code] = 0;
        }

        foreach (var kvp in tradeFlows)
        {
            var (exporter, importer) = kvp.Key;
            if (countryCodes.Contains(exporter) && countryCodes.Contains(importer))
            {
                outDegree[exporter] += kvp.Value;
            }
        }

        // PageRank iteration
        for (int iter = 0; iter < maxIterations; iter++)
        {
            // Random jump probability (teleportation)
            double randomJump = (1 - dampingFactor) / n;

            foreach (var code in countryCodes)
            {
                // Start with random jump component
                double sum = randomJump;

                // Add contributions from incoming edges (importers)
                foreach (var kvp in tradeFlows)
                {
                    var (exporter, importer) = kvp.Key;

                    // If this country imports from another country
                    if (importer == code && countryCodes.Contains(exporter))
                    {
                        // Contribution weighted by trade share
                        if (outDegree[exporter] > 0)
                        {
                            double weight = kvp.Value / outDegree[exporter];
                            sum += dampingFactor * weight * pageRank[exporter];
                        }
                    }
                }

                newPageRank[code] = sum;
            }

            // Check convergence
            double diff = countryCodes.Sum(c =>
                Math.Abs(newPageRank[c] - pageRank[c]));

            if (diff < tolerance)
            {
                _logger.LogInformation($"PageRank converged in {iter + 1} iterations");
                break;
            }

            // Update for next iteration
            pageRank = new Dictionary<int, double>(newPageRank);
        }

        // Normalize to [0, 1] range for consistency with other metrics
        double maxPR = newPageRank.Values.Max();
        if (maxPR > 0)
        {
            var codes = newPageRank.Keys.ToList();
            foreach (var code in codes)
            {
                newPageRank[code] /= maxPR;
            }
        }

        return newPageRank;
    }

    /// <summary>
    /// Detects communities using the Louvain algorithm.
    /// Groups countries into trade communities based on network structure.
    /// Returns a dictionary mapping country codes to community IDs.
    /// </summary>
    private Dictionary<int, int> DetectCommunities(
        Dictionary<(int, int), double> tradeFlows,
        List<int> countryCodes,
        int maxIterations = 10)
    {
        // Initialize: each node in its own community
        var communityAssignment = new Dictionary<int, int>();
        for (int i = 0; i < countryCodes.Count; i++)
        {
            communityAssignment[countryCodes[i]] = i;
        }

        // Build weighted adjacency list
        var adjacency = new Dictionary<int, Dictionary<int, double>>();
        foreach (var code in countryCodes)
        {
            adjacency[code] = new Dictionary<int, double>();
        }

        double totalWeight = 0;
        foreach (var kvp in tradeFlows)
        {
            var (exporter, importer) = kvp.Key;
            if (countryCodes.Contains(exporter) && countryCodes.Contains(importer))
            {
                var weight = kvp.Value;

                // Undirected: add both directions
                if (!adjacency[exporter].ContainsKey(importer))
                    adjacency[exporter][importer] = 0;
                if (!adjacency[importer].ContainsKey(exporter))
                    adjacency[importer][exporter] = 0;

                adjacency[exporter][importer] += weight;
                adjacency[importer][exporter] += weight;
                totalWeight += weight * 2; // count both directions
            }
        }

        // Calculate node degrees (sum of edge weights)
        var nodeDegrees = new Dictionary<int, double>();
        foreach (var code in countryCodes)
        {
            nodeDegrees[code] = adjacency[code].Values.Sum();
        }

        // Louvain algorithm: iteratively optimize modularity
        bool improved = true;
        int iteration = 0;

        while (improved && iteration < maxIterations)
        {
            improved = false;
            iteration++;

            // For each node, try moving to neighbor communities
            foreach (var node in countryCodes)
            {
                var currentCommunity = communityAssignment[node];
                var bestCommunity = currentCommunity;
                double bestModularityGain = 0;

                // Get unique neighbor communities
                var neighborCommunities = new HashSet<int>();
                foreach (var neighbor in adjacency[node].Keys)
                {
                    neighborCommunities.Add(communityAssignment[neighbor]);
                }

                // Try each neighbor community
                foreach (var targetCommunity in neighborCommunities)
                {
                    if (targetCommunity == currentCommunity)
                        continue;

                    // Calculate modularity gain from moving node to target community
                    double gain = CalculateModularityGain(
                        node, currentCommunity, targetCommunity,
                        communityAssignment, adjacency, nodeDegrees, totalWeight);

                    if (gain > bestModularityGain)
                    {
                        bestModularityGain = gain;
                        bestCommunity = targetCommunity;
                    }
                }

                // Move node to best community if it improves modularity
                if (bestCommunity != currentCommunity)
                {
                    communityAssignment[node] = bestCommunity;
                    improved = true;
                }
            }
        }

        // Renumber communities to be contiguous (0, 1, 2, ...)
        var uniqueCommunities = communityAssignment.Values.Distinct().OrderBy(x => x).ToList();
        var communityMapping = new Dictionary<int, int>();
        for (int i = 0; i < uniqueCommunities.Count; i++)
        {
            communityMapping[uniqueCommunities[i]] = i;
        }

        var finalAssignment = new Dictionary<int, int>();
        foreach (var kvp in communityAssignment)
        {
            finalAssignment[kvp.Key] = communityMapping[kvp.Value];
        }

        _logger.LogInformation($"Louvain community detection: {uniqueCommunities.Count} communities found in {iteration} iterations");

        return finalAssignment;
    }

    /// <summary>
    /// Calculates the modularity gain from moving a node to a different community.
    /// </summary>
    private double CalculateModularityGain(
        int node,
        int fromCommunity,
        int toCommunity,
        Dictionary<int, int> communities,
        Dictionary<int, Dictionary<int, double>> adjacency,
        Dictionary<int, double> nodeDegrees,
        double totalWeight)
    {
        if (totalWeight == 0) return 0;

        // Sum of weights to nodes in target community
        double weightTo = 0;
        // Sum of weights to nodes in source community
        double weightFrom = 0;

        foreach (var neighbor in adjacency[node].Keys)
        {
            var weight = adjacency[node][neighbor];
            if (communities[neighbor] == toCommunity)
                weightTo += weight;
            if (communities[neighbor] == fromCommunity)
                weightFrom += weight;
        }

        double nodeDeg = nodeDegrees[node];

        // Sum of degrees in target community (excluding the node itself)
        double sumInTo = 0;
        // Sum of degrees in source community (excluding the node itself)
        double sumInFrom = 0;

        foreach (var kvp in communities)
        {
            if (kvp.Key == node) continue;

            if (kvp.Value == toCommunity)
                sumInTo += nodeDegrees[kvp.Key];
            if (kvp.Value == fromCommunity)
                sumInFrom += nodeDegrees[kvp.Key];
        }

        // Modularity gain formula
        double gain = (weightTo - weightFrom) / totalWeight
                      - nodeDeg * (sumInTo - sumInFrom) / (totalWeight * totalWeight);

        return gain;
    }

    /// <summary>
    /// Calculates HITS (Hyperlink-Induced Topic Search) algorithm for trade networks
    /// Hub score: measures importance as an IMPORTER (country that imports from many important exporters)
    /// Authority score: measures importance as an EXPORTER (country that exports to many important importers)
    /// </summary>
    private (Dictionary<int, double>, Dictionary<int, double>) CalculateHITS(
        Dictionary<(int, int), double> tradeFlows,
        List<int> countryCodes,
        int maxIterations = 50)
    {
        // Initialize hub and authority scores to 1
        var hubScores = new Dictionary<int, double>();
        var authorityScores = new Dictionary<int, double>();

        foreach (var country in countryCodes)
        {
            hubScores[country] = 1.0;
            authorityScores[country] = 1.0;
        }

        // Build adjacency structure for efficiency
        // outgoing[i] = list of (destination, weight) pairs for exports from country i
        // incoming[i] = list of (source, weight) pairs for imports to country i
        var outgoing = new Dictionary<int, List<(int dest, double weight)>>();
        var incoming = new Dictionary<int, List<(int source, double weight)>>();

        foreach (var country in countryCodes)
        {
            outgoing[country] = new List<(int, double)>();
            incoming[country] = new List<(int, double)>();
        }

        // Create a HashSet for O(1) lookup
        var countrySet = new HashSet<int>(countryCodes);

        foreach (var flow in tradeFlows)
        {
            var (exporter, importer) = flow.Key;
            var value = flow.Value;

            // Only process flows where both countries are in our top N list
            if (!countrySet.Contains(exporter) || !countrySet.Contains(importer))
                continue;

            // exporter -> importer with value
            outgoing[exporter].Add((importer, value));
            incoming[importer].Add((exporter, value));
        }

        // Iteratively update hub and authority scores
        for (int iter = 0; iter < maxIterations; iter++)
        {
            var newAuthorityScores = new Dictionary<int, double>();
            var newHubScores = new Dictionary<int, double>();

            // Authority update: a country's authority score = sum of hub scores of countries that import from it
            // (weighted by trade volume)
            foreach (var country in countryCodes)
            {
                double authSum = 0;
                foreach (var (importer, weight) in outgoing[country])
                {
                    authSum += hubScores[importer] * weight;
                }
                newAuthorityScores[country] = authSum;
            }

            // Hub update: a country's hub score = sum of authority scores of countries it imports from
            // (weighted by trade volume)
            foreach (var country in countryCodes)
            {
                double hubSum = 0;
                foreach (var (exporter, weight) in incoming[country])
                {
                    hubSum += authorityScores[exporter] * weight;
                }
                newHubScores[country] = hubSum;
            }

            // Normalize scores
            double authNorm = Math.Sqrt(newAuthorityScores.Values.Sum(a => a * a));
            double hubNorm = Math.Sqrt(newHubScores.Values.Sum(h => h * h));

            if (authNorm > 0)
            {
                foreach (var country in countryCodes)
                {
                    authorityScores[country] = newAuthorityScores[country] / authNorm;
                }
            }

            if (hubNorm > 0)
            {
                foreach (var country in countryCodes)
                {
                    hubScores[country] = newHubScores[country] / hubNorm;
                }
            }
        }

        _logger.LogInformation($"HITS algorithm converged after {maxIterations} iterations");

        return (hubScores, authorityScores);
    }

    // Detect network motifs (structural patterns)
    private Dictionary<string, object> DetectNetworkMotifs(
        Dictionary<(int, int), double> tradeFlows,
        List<int> countryCodes,
        Dictionary<int, string> codeToName)
    {
        var motifs = new Dictionary<string, object>();

        // Build adjacency list for efficient traversal
        var outgoing = new Dictionary<int, HashSet<int>>();
        var countrySet = new HashSet<int>(countryCodes);

        foreach (var country in countryCodes)
        {
            outgoing[country] = new HashSet<int>();
        }

        foreach (var flow in tradeFlows)
        {
            var (exporter, importer) = flow.Key;
            if (countrySet.Contains(exporter) && countrySet.Contains(importer))
            {
                outgoing[exporter].Add(importer);
            }
        }

        // Detect triangles (A→B→C→A)
        var triangles = DetectTriangles(outgoing, countryCodes, codeToName);
        motifs["triangles"] = triangles;

        // Detect linear chains (A→B→C where A doesn't connect to C)
        var chains = DetectLinearChains(outgoing, countryCodes, codeToName);
        motifs["linearChains"] = chains;

        // Detect hub patterns (countries with many outgoing or incoming connections)
        var hubs = DetectHubPatterns(outgoing, countryCodes, codeToName);
        motifs["hubPatterns"] = hubs;

        _logger.LogInformation($"Motif detection: {triangles.Count} triangles, {chains.Count} chains, {hubs.Count} hubs");

        return motifs;
    }

    // Detect triangular trade patterns (A→B→C→A)
    private List<object> DetectTriangles(Dictionary<int, HashSet<int>> outgoing, List<int> countryCodes, Dictionary<int, string> codeToName)
    {
        var triangles = new List<object>();
        var seen = new HashSet<string>();

        foreach (var a in countryCodes)
        {
            foreach (var b in outgoing[a])
            {
                foreach (var c in outgoing[b])
                {
                    // Check if c connects back to a, forming a triangle
                    if (outgoing[c].Contains(a))
                    {
                        // Create a sorted key to avoid duplicates (A,B,C) = (B,C,A) = (C,A,B)
                        var nodes = new List<int> { a, b, c };
                        nodes.Sort();
                        var key = $"{nodes[0]}-{nodes[1]}-{nodes[2]}";

                        if (!seen.Contains(key))
                        {
                            seen.Add(key);
                            var nameA = codeToName.GetValueOrDefault(a, a.ToString());
                            var nameB = codeToName.GetValueOrDefault(b, b.ToString());
                            var nameC = codeToName.GetValueOrDefault(c, c.ToString());

                            triangles.Add(new
                            {
                                type = "triangle",
                                nodes = new List<string> { nameA, nameB, nameC },
                                pattern = $"{nameA}→{nameB}→{nameC}→{nameA}"
                            });
                        }
                    }
                }
            }
        }

        return triangles;
    }

    // Detect linear chain patterns (A→B→C where A doesn't directly connect to C)
    private List<object> DetectLinearChains(Dictionary<int, HashSet<int>> outgoing, List<int> countryCodes, Dictionary<int, string> codeToName)
    {
        var chains = new List<object>();
        var seen = new HashSet<string>();

        foreach (var a in countryCodes)
        {
            foreach (var b in outgoing[a])
            {
                foreach (var c in outgoing[b])
                {
                    // Check if a does NOT connect to c (linear chain)
                    if (!outgoing[a].Contains(c) && a != c)
                    {
                        var key = $"{a}-{b}-{c}";
                        if (!seen.Contains(key))
                        {
                            seen.Add(key);
                            var nameA = codeToName.GetValueOrDefault(a, a.ToString());
                            var nameB = codeToName.GetValueOrDefault(b, b.ToString());
                            var nameC = codeToName.GetValueOrDefault(c, c.ToString());

                            chains.Add(new
                            {
                                type = "linearChain",
                                nodes = new List<string> { nameA, nameB, nameC },
                                intermediary = nameB,
                                pattern = $"{nameA}→{nameB}→{nameC}"
                            });
                        }
                    }
                }
            }
        }

        // Limit to top chains to avoid too much data
        return chains.Take(50).ToList();
    }

    // Detect hub patterns (countries acting as central intermediaries)
    private List<object> DetectHubPatterns(Dictionary<int, HashSet<int>> outgoing, List<int> countryCodes, Dictionary<int, string> codeToName)
    {
        var hubs = new List<object>();

        // Calculate incoming connections
        var incoming = new Dictionary<int, HashSet<int>>();
        foreach (var country in countryCodes)
        {
            incoming[country] = new HashSet<int>();
        }

        foreach (var kvp in outgoing)
        {
            foreach (var dest in kvp.Value)
            {
                incoming[dest].Add(kvp.Key);
            }
        }

        foreach (var hub in countryCodes)
        {
            var outDegree = outgoing[hub].Count;
            var inDegree = incoming[hub].Count;
            var totalDegree = outDegree + inDegree;

            // Consider a hub if it has at least 5 connections
            if (totalDegree >= 5)
            {
                var hubName = codeToName.GetValueOrDefault(hub, hub.ToString());

                hubs.Add(new
                {
                    type = "hub",
                    node = hubName,
                    outDegree = outDegree,
                    inDegree = inDegree,
                    totalDegree = totalDegree,
                    connectedNodes = new
                    {
                        exportTo = outgoing[hub].Select(c => codeToName.GetValueOrDefault(c, c.ToString())).ToList(),
                        importFrom = incoming[hub].Select(c => codeToName.GetValueOrDefault(c, c.ToString())).ToList()
                    }
                });
            }
        }

        // Sort by total degree descending
        return hubs.OrderByDescending(h => ((dynamic)h).totalDegree).ToList();
    }

    /// <summary>
    /// Get bilateral trade analysis between two countries at HS6 product level
    /// </summary>
    /// <param name="year">Year for analysis</param>
    /// <param name="country1Code">First country code (BACI format)</param>
    /// <param name="country2Code">Second country code (BACI format)</param>
    /// <returns>Top 4 products exported and imported between the two countries</returns>
    [HttpGet("bilateral-trade")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(typeof(ErrorResponse), 400)]
    [ProducesResponseType(typeof(ErrorResponse), 500)]
    public async Task<ActionResult<object>> GetBilateralTrade(
        [FromQuery] int year = 2020,
        [FromQuery] int country1Code = 0,
        [FromQuery] int country2Code = 0)
    {
        try
        {
            if (country1Code == 0 || country2Code == 0)
            {
                return BadRequest(new ErrorResponse(
                    "InvalidParameters",
                    "Both country codes are required",
                    "country1Code and country2Code must be provided"));
            }

            _logger.LogInformation("Analyzing bilateral trade between {Country1} and {Country2} for year {Year}",
                country1Code, country2Code, year);

            var startTime = DateTime.UtcNow;

            // Construct BACI file path
            var baciPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "..", "..", "Data", "baci", "raw",
                $"BACI_HS92_Y{year}_V202501.csv");

            if (!System.IO.File.Exists(baciPath))
            {
                return BadRequest(new ErrorResponse(
                    "FileNotFound",
                    $"BACI data for year {year} not found",
                    "Available years: 1995-2023"));
            }

            // Load product descriptions
            var productPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "..", "..", "Data", "baci", "raw",
                "product_codes_HS92_V202501.csv");

            var productDescriptions = new Dictionary<string, string>();
            if (System.IO.File.Exists(productPath))
            {
                using (var reader = new StreamReader(productPath))
                {
                    await reader.ReadLineAsync(); // Skip header
                    string? line;
                    while ((line = await reader.ReadLineAsync()) != null)
                    {
                        var parts = line.Split(',', 2);
                        if (parts.Length >= 2)
                        {
                            var code = parts[0].Trim('"');
                            var description = parts[1].Trim('"');
                            productDescriptions[code] = description;
                        }
                    }
                }
                _logger.LogInformation("Loaded {Count} product descriptions", productDescriptions.Count);
            }

            // Parse BACI CSV and filter bilateral trade
            var exports = new Dictionary<string, double>(); // country1 -> country2
            var imports = new Dictionary<string, double>(); // country1 <- country2

            using (var reader = new StreamReader(baciPath))
            {
                await reader.ReadLineAsync(); // Skip header

                string? line;
                int linesProcessed = 0;
                while ((line = await reader.ReadLineAsync()) != null)
                {
                    linesProcessed++;
                    var parts = line.Split(',');
                    if (parts.Length >= 5)
                    {
                        if (!int.TryParse(parts[1], out int exporter)) continue;
                        if (!int.TryParse(parts[2], out int importer)) continue;
                        if (!double.TryParse(parts[4], out double value)) continue;

                        var productCode = parts[3].Trim('"');

                        // Country1 exports to Country2
                        if (exporter == country1Code && importer == country2Code)
                        {
                            if (!exports.ContainsKey(productCode))
                                exports[productCode] = 0;
                            exports[productCode] += value;
                        }
                        // Country1 imports from Country2
                        else if (exporter == country2Code && importer == country1Code)
                        {
                            if (!imports.ContainsKey(productCode))
                                imports[productCode] = 0;
                            imports[productCode] += value;
                        }
                    }
                }
                _logger.LogInformation("Processed {Lines} lines from BACI", linesProcessed);
            }

            // Get top 4 exports and imports
            var topExports = exports
                .OrderByDescending(x => x.Value)
                .Take(4)
                .Select(x => new
                {
                    productCode = x.Key,
                    description = productDescriptions.GetValueOrDefault(x.Key, "Unknown product"),
                    value = x.Value,
                    valueMillions = x.Value / 1000.0 // Convert thousands to millions
                })
                .ToList();

            var topImports = imports
                .OrderByDescending(x => x.Value)
                .Take(4)
                .Select(x => new
                {
                    productCode = x.Key,
                    description = productDescriptions.GetValueOrDefault(x.Key, "Unknown product"),
                    value = x.Value,
                    valueMillions = x.Value / 1000.0
                })
                .ToList();

            var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;

            var response = ApiResponse<object>.SuccessResponse(new
            {
                year = year,
                country1Code = country1Code,
                country2Code = country2Code,
                exports = topExports,
                imports = topImports,
                totalExports = exports.Sum(x => x.Value) / 1000.0,
                totalImports = imports.Sum(x => x.Value) / 1000.0,
                productCount = new
                {
                    exports = exports.Count,
                    imports = imports.Count
                },
                processingTimeMs = elapsed
            });

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error analyzing bilateral trade");
            return StatusCode(500, new ErrorResponse(
                "InternalServerError",
                "Failed to analyze bilateral trade",
                ex.Message
            ));
        }
    }

    /// <summary>
    /// Get bilateral trade time series between two countries (1996-2023)
    /// </summary>
    /// <param name="country1Code">First country code (BACI format)</param>
    /// <param name="country2Code">Second country code (BACI format)</param>
    /// <returns>Annual exports, imports, and balance for all available years</returns>
    [HttpGet("bilateral-trade-timeseries")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(typeof(ErrorResponse), 400)]
    [ProducesResponseType(typeof(ErrorResponse), 500)]
    public async Task<ActionResult<object>> GetBilateralTradeTimeSeries(
        [FromQuery] int country1Code = 0,
        [FromQuery] int country2Code = 0)
    {
        try
        {
            if (country1Code == 0 || country2Code == 0)
            {
                return BadRequest(new ErrorResponse(
                    "InvalidParameters",
                    "Both country codes are required",
                    "country1Code and country2Code must be provided"));
            }

            _logger.LogInformation("Loading bilateral trade time series: {Country1} <-> {Country2}",
                country1Code, country2Code);

            var startTime = DateTime.UtcNow;

            // Years available in BACI database
            var availableYears = new List<int>();
            for (int year = 1996; year <= 2023; year++)
            {
                var baciPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "..", "..", "Data", "baci", "raw",
                    $"BACI_HS92_Y{year}_V202501.csv");

                if (System.IO.File.Exists(baciPath))
                {
                    availableYears.Add(year);
                }
            }

            if (availableYears.Count == 0)
            {
                return BadRequest(new ErrorResponse(
                    "NoDataAvailable",
                    "No BACI data files found",
                    "Available years: none"));
            }

            var years = new List<int>();
            var exports = new List<double>();
            var imports = new List<double>();
            var balance = new List<double>();

            // Process each year
            foreach (var year in availableYears)
            {
                var baciPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "..", "..", "Data", "baci", "raw",
                    $"BACI_HS92_Y{year}_V202501.csv");

                double totalExports = 0;
                double totalImports = 0;

                using (var reader = new StreamReader(baciPath))
                {
                    await reader.ReadLineAsync(); // Skip header

                    string? line;
                    while ((line = await reader.ReadLineAsync()) != null)
                    {
                        var parts = line.Split(',');
                        if (parts.Length >= 5)
                        {
                            if (!int.TryParse(parts[1], out int exporter)) continue;
                            if (!int.TryParse(parts[2], out int importer)) continue;
                            if (!double.TryParse(parts[4], out double value)) continue;

                            // Country1 exports to Country2
                            if (exporter == country1Code && importer == country2Code)
                            {
                                totalExports += value;
                            }
                            // Country1 imports from Country2
                            else if (exporter == country2Code && importer == country1Code)
                            {
                                totalImports += value;
                            }
                        }
                    }
                }

                // Convert thousands to millions and store
                years.Add(year);
                exports.Add(totalExports / 1000.0);
                imports.Add(totalImports / 1000.0);
                balance.Add((totalExports - totalImports) / 1000.0);

                _logger.LogInformation("Year {Year}: Exports=${Exports}M, Imports=${Imports}M",
                    year, totalExports / 1000.0, totalImports / 1000.0);
            }

            var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;

            var response = ApiResponse<object>.SuccessResponse(new
            {
                country1Code = country1Code,
                country2Code = country2Code,
                years = years,
                exports = exports,
                imports = imports,
                balance = balance,
                dataPoints = years.Count,
                processingTimeMs = elapsed
            });

            _logger.LogInformation("Time series loaded: {Years} years in {Ms}ms", years.Count, elapsed);

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading bilateral trade time series");
            return StatusCode(500, new ErrorResponse(
                "InternalServerError",
                "Failed to load time series",
                ex.Message
            ));
        }
    }

    [HttpGet("countries")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(typeof(ErrorResponse), 500)]
    public async Task<ActionResult<object>> GetCountries()
    {
        try
        {
            var sw = Stopwatch.StartNew();

            // Load country mappings from diccionario_codigos_compl.csv
            var countryPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "..", "..", "Data", "baci", "raw",
                "diccionario_codigos_compl.csv");

            var countries = new List<object>();

            if (System.IO.File.Exists(countryPath))
            {
                using (var reader = new StreamReader(countryPath))
                {
                    await reader.ReadLineAsync(); // Skip header: country_code,country_name,country_iso2,country_iso3,region
                    string? line;
                    while ((line = await reader.ReadLineAsync()) != null)
                    {
                        var parts = line.Split(',');
                        if (parts.Length >= 4)
                        {
                            if (int.TryParse(parts[0].Trim(), out int code))
                            {
                                var name = parts[1].Trim().Trim('"');
                                var iso3 = parts[3].Trim().Trim('"');

                                countries.Add(new
                                {
                                    code = code,
                                    iso3 = iso3,
                                    name = name
                                });
                            }
                        }
                    }
                }
            }

            sw.Stop();

            var response = ApiResponse<object>.SuccessResponse(new
            {
                countries = countries.OrderBy(c => ((dynamic)c).name).ToList(),
                count = countries.Count,
                processingTimeMs = sw.Elapsed.TotalMilliseconds
            });

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading countries");
            return StatusCode(500, new ErrorResponse(
                "InternalServerError",
                "Failed to load countries",
                ex.Message
            ));
        }
    }

    [HttpGet("regional-integration")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(typeof(ErrorResponse), 400)]
    [ProducesResponseType(typeof(ErrorResponse), 500)]
    public async Task<ActionResult<object>> GetRegionalIntegration(
        [FromQuery] int year = 2020)
    {
        try
        {
            var sw = Stopwatch.StartNew();

            // Load country-region mappings
            var countryPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "..", "..", "Data", "baci", "raw",
                "diccionario_codigos_compl.csv");

            var codeToRegion = new Dictionary<int, string>();
            var regionNames = new HashSet<string>();

            if (System.IO.File.Exists(countryPath))
            {
                using (var reader = new StreamReader(countryPath))
                {
                    await reader.ReadLineAsync(); // Skip header
                    string? line;
                    while ((line = await reader.ReadLineAsync()) != null)
                    {
                        var parts = line.Split(',');
                        if (parts.Length >= 5)
                        {
                            if (int.TryParse(parts[0].Trim(), out int code))
                            {
                                var region = parts[4].Trim().Trim('"');
                                if (!string.IsNullOrEmpty(region) && region != "NA")
                                {
                                    codeToRegion[code] = region;
                                    regionNames.Add(region);
                                }
                            }
                        }
                    }
                }
            }

            _logger.LogInformation($"Loaded {codeToRegion.Count} country-region mappings, {regionNames.Count} regions");

            // Initialize region statistics
            var regionStats = new Dictionary<string, (double intraRegional, double extraRegional)>();
            foreach (var region in regionNames)
            {
                regionStats[region] = (0.0, 0.0);
            }

            // Parse BACI data
            var baciPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "..", "..", "Data", "baci", "raw",
                $"BACI_HS92_Y{year}_V202501.csv");

            if (!System.IO.File.Exists(baciPath))
            {
                return BadRequest(new ErrorResponse(
                    "FileNotFound",
                    $"BACI data file not found for year {year}",
                    baciPath));
            }

            int linesProcessed = 0;
            using (var reader = new StreamReader(baciPath))
            {
                await reader.ReadLineAsync(); // Skip header
                string? line;
                while ((line = await reader.ReadLineAsync()) != null)
                {
                    var parts = line.Split(',');
                    if (parts.Length >= 5)
                    {
                        if (int.TryParse(parts[1], out int exporter) &&
                            int.TryParse(parts[2], out int importer) &&
                            double.TryParse(parts[4], out double value))
                        {
                            // Get regions
                            if (codeToRegion.TryGetValue(exporter, out var exporterRegion) &&
                                codeToRegion.TryGetValue(importer, out var importerRegion))
                            {
                                // Check if intra or extra regional
                                if (exporterRegion == importerRegion)
                                {
                                    // Intra-regional trade (count for the exporter's region)
                                    var stats = regionStats[exporterRegion];
                                    stats.intraRegional += value;
                                    regionStats[exporterRegion] = stats;
                                }
                                else
                                {
                                    // Extra-regional trade
                                    var expStats = regionStats[exporterRegion];
                                    expStats.extraRegional += value;
                                    regionStats[exporterRegion] = expStats;

                                    var impStats = regionStats[importerRegion];
                                    impStats.extraRegional += value;
                                    regionStats[importerRegion] = impStats;
                                }
                            }
                        }
                    }
                    linesProcessed++;
                }
            }

            _logger.LogInformation($"Processed {linesProcessed} lines from BACI for regional integration analysis");

            // Calculate integration metrics and format output
            var results = regionStats
                .Where(r => r.Value.intraRegional > 0 || r.Value.extraRegional > 0)
                .Select(r =>
                {
                    var total = r.Value.intraRegional + r.Value.extraRegional;
                    var integrationIndex = total > 0 ? r.Value.intraRegional / total : 0;

                    // Format region name: replace underscores with spaces
                    var formattedName = r.Key.Replace("_", " ");

                    return new
                    {
                        region = formattedName,
                        regionCode = r.Key,
                        intraRegional = r.Value.intraRegional / 1000.0, // Convert to millions USD
                        extraRegional = r.Value.extraRegional / 1000.0, // Convert to millions USD
                        totalTrade = total / 1000.0,
                        integrationIndex = integrationIndex * 100, // As percentage
                        intraShare = integrationIndex * 100,
                        extraShare = (1 - integrationIndex) * 100
                    };
                })
                .OrderByDescending(r => r.integrationIndex)
                .ToList();

            sw.Stop();

            var response = ApiResponse<object>.SuccessResponse(new
            {
                year = year,
                regions = results,
                totalRegions = results.Count,
                processingTimeMs = sw.Elapsed.TotalMilliseconds
            });

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculating regional integration");
            return StatusCode(500, new ErrorResponse(
                "InternalServerError",
                "Failed to calculate regional integration",
                ex.Message
            ));
        }
    }
}
