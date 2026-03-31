using ResearchAutomation.Agents.Core.Agents.Base;
using ResearchAutomation.Agents.Models.Network;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;

namespace ResearchAutomation.Agents.Core.Agents.NetworkAgents;

/// <summary>
/// Agent responsible for visualizing trade networks
/// Exports to multiple formats: Cytoscape.js (JSON), Gephi (GEXF), and HTML
/// Applies visual styles based on structural positions and centrality metrics
/// </summary>
public class NetworkVisualizationAgent : BaseAgent
{
    public override AgentType Type => AgentType.NetworkVisualizer;

    public override IReadOnlyList<AgentCapability> Capabilities =>
        new List<AgentCapability>
        {
            AgentCapability.VisualizeNetworks
        };

    public NetworkVisualizationAgent(ILogger logger)
        : base(logger, "NetworkVisualization")
    {
    }

    protected override async Task<AgentResult> ExecuteTaskAsync(AgentTask task, CancellationToken cancellationToken)
    {
        var startTime = DateTime.UtcNow;

        try
        {
            _logger.LogInformation("🎨 NetworkVisualizationAgent starting visualization");

            // Extract parameters
            var network = GetParameter<TradeNetwork>(task, "network");
            var outputPath = GetParameter<string>(task, "outputPath") ?? "Data/output/network";
            var format = GetParameter<string>(task, "format") ?? "all";
            var includeLabels = GetParameter<bool?>(task, "includeLabels") ?? true;
            var minTradeValue = GetParameter<double?>(task, "minTradeValue");

            if (network == null)
            {
                return AgentResult.Failure(task.TaskId, AgentId, "No network provided");
            }

            _logger.LogInformation($"Visualizing network: {network.Nodes.Count} nodes, {network.Edges.Count} edges");

            // Create output directory if it doesn't exist
            var outputDir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(outputDir) && !Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
                _logger.LogInformation($"Created output directory: {outputDir}");
            }

            // Filter edges if minTradeValue is specified
            var edgesToVisualize = network.Edges;
            if (minTradeValue.HasValue)
            {
                edgesToVisualize = network.Edges
                    .Where(e => e.TradeValue >= minTradeValue.Value)
                    .ToList();
                _logger.LogInformation($"Filtered edges: {edgesToVisualize.Count} (min value: ${minTradeValue.Value:N0})");
            }

            var result = AgentResult.Success(task.TaskId, AgentId);

            // Generate visualizations based on format
            if (format == "all" || format == "cytoscape")
            {
                var cytoscapePath = $"{outputPath}.json";
                await GenerateCytoscapeJSON(network, edgesToVisualize.ToList(), cytoscapePath, includeLabels);
                result.WithData("cytoscapeFile", cytoscapePath);
                _logger.LogInformation($"✅ Generated Cytoscape.js file: {cytoscapePath}");
            }

            if (format == "all" || format == "gephi")
            {
                var gephiPath = $"{outputPath}.gexf";
                await GenerateGephiGEXF(network, edgesToVisualize.ToList(), gephiPath, includeLabels);
                result.WithData("gephiFile", gephiPath);
                _logger.LogInformation($"✅ Generated Gephi GEXF file: {gephiPath}");
            }

            if (format == "all" || format == "html")
            {
                var htmlPath = $"{outputPath}.html";
                await GenerateInteractiveHTML(network, edgesToVisualize.ToList(), htmlPath, includeLabels);
                result.WithData("htmlFile", htmlPath);
                _logger.LogInformation($"✅ Generated interactive HTML: {htmlPath}");
            }

            result.Metadata["nodeCount"] = network.Nodes.Count.ToString();
            result.Metadata["edgeCount"] = edgesToVisualize.Count.ToString();
            result.Metadata["duration"] = (DateTime.UtcNow - startTime).TotalSeconds.ToString("F3");

            _logger.LogInformation($"🎨 Visualization complete");

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error generating visualization");
            return AgentResult.Failure(task.TaskId, AgentId, $"Visualization failed: {ex.Message}", ex);
        }
    }

    private async Task GenerateCytoscapeJSON(
        TradeNetwork network,
        List<NetworkEdge> edges,
        string filePath,
        bool includeLabels)
    {
        var cytoscapeData = new
        {
            elements = new
            {
                nodes = network.Nodes.Select(node => new
                {
                    data = new
                    {
                        id = node.ISO3,
                        label = includeLabels ? node.ISO3 : null,
                        centrality = node.EigenvectorCentrality,
                        position = node.StructuralPosition.ToString(),
                        exports = node.TotalExports,
                        imports = node.TotalImports,
                        gdp = node.GDP,
                        degree = node.InDegreeCentrality + node.OutDegreeCentrality,
                        betweenness = node.BetweennessCentrality,
                        closeness = node.ClosenessCentrality,
                        eigenvector = node.EigenvectorCentrality
                    }
                }).ToList(),
                edges = edges.Select((edge, index) => new
                {
                    data = new
                    {
                        id = $"{edge.SourceISO3}-{edge.TargetISO3}",
                        source = edge.SourceISO3,
                        target = edge.TargetISO3,
                        weight = edge.TradeValue,
                        flowType = edge.FlowType.ToString()
                    }
                }).ToList()
            },
            style = GetCytoscapeStyles()
        };

        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        var json = JsonSerializer.Serialize(cytoscapeData, options);
        await File.WriteAllTextAsync(filePath, json);
    }

    private List<object> GetCytoscapeStyles()
    {
        return new List<object>
        {
            new
            {
                selector = "node",
                style = new
                {
                    label = "data(label)",
                    backgroundColor = "data(position)",
                    width = "mapData(centrality, 0, 1, 20, 100)",
                    height = "mapData(centrality, 0, 1, 20, 100)",
                    fontSize = 12,
                    color = "#000"
                }
            },
            new
            {
                selector = "node[position = 'Center']",
                style = new { backgroundColor = "#2196F3" } // Blue
            },
            new
            {
                selector = "node[position = 'SemiPeriphery']",
                style = new { backgroundColor = "#4CAF50" } // Green
            },
            new
            {
                selector = "node[position = 'Periphery']",
                style = new { backgroundColor = "#FF9800" } // Orange
            },
            new
            {
                selector = "edge",
                style = new
                {
                    width = "mapData(weight, 0, 1000000000, 1, 10)",
                    lineColor = "#999",
                    targetArrowColor = "#999",
                    targetArrowShape = "triangle",
                    curveStyle = "bezier",
                    opacity = 0.3
                }
            }
        };
    }

    private async Task GenerateGephiGEXF(
        TradeNetwork network,
        List<NetworkEdge> edges,
        string filePath,
        bool includeLabels)
    {
        XNamespace ns = "http://www.gexf.net/1.2draft";
        XNamespace viz = "http://www.gexf.net/1.2draft/viz";

        var gexf = new XDocument(
            new XDeclaration("1.0", "UTF-8", null),
            new XElement(ns + "gexf",
                new XAttribute("version", "1.2"),
                new XAttribute(XNamespace.Xmlns + "viz", viz.NamespaceName),
                new XElement(ns + "meta",
                    new XElement(ns + "creator", "ResearchAutomation.Agents"),
                    new XElement(ns + "description", $"Trade Network {network.Year}")),
                new XElement(ns + "graph",
                    new XAttribute("mode", "static"),
                    new XAttribute("defaultedgetype", "directed"),

                    // Define node attributes
                    new XElement(ns + "attributes",
                        new XAttribute("class", "node"),
                        new XElement(ns + "attribute",
                            new XAttribute("id", "0"),
                            new XAttribute("title", "position"),
                            new XAttribute("type", "string")),
                        new XElement(ns + "attribute",
                            new XAttribute("id", "1"),
                            new XAttribute("title", "centrality"),
                            new XAttribute("type", "double")),
                        new XElement(ns + "attribute",
                            new XAttribute("id", "2"),
                            new XAttribute("title", "exports"),
                            new XAttribute("type", "double")),
                        new XElement(ns + "attribute",
                            new XAttribute("id", "3"),
                            new XAttribute("title", "imports"),
                            new XAttribute("type", "double"))),

                    // Nodes
                    new XElement(ns + "nodes",
                        network.Nodes.Select(node => new XElement(ns + "node",
                            new XAttribute("id", node.ISO3),
                            new XAttribute("label", includeLabels ? node.ISO3 : ""),
                            new XElement(ns + "attvalues",
                                new XElement(ns + "attvalue",
                                    new XAttribute("for", "0"),
                                    new XAttribute("value", node.StructuralPosition)),
                                new XElement(ns + "attvalue",
                                    new XAttribute("for", "1"),
                                    new XAttribute("value", node.EigenvectorCentrality)),
                                new XElement(ns + "attvalue",
                                    new XAttribute("for", "2"),
                                    new XAttribute("value", node.TotalExports)),
                                new XElement(ns + "attvalue",
                                    new XAttribute("for", "3"),
                                    new XAttribute("value", node.TotalImports))),
                            // Color based on position
                            new XElement(viz + "color",
                                new XAttribute("r", GetColorR(node.StructuralPosition)),
                                new XAttribute("g", GetColorG(node.StructuralPosition)),
                                new XAttribute("b", GetColorB(node.StructuralPosition))),
                            // Size based on centrality
                            new XElement(viz + "size",
                                new XAttribute("value", Math.Max(1, node.EigenvectorCentrality * 50)))))),

                    // Edges
                    new XElement(ns + "edges",
                        edges.Select((edge, index) => new XElement(ns + "edge",
                            new XAttribute("id", index),
                            new XAttribute("source", edge.SourceISO3),
                            new XAttribute("target", edge.TargetISO3),
                            new XAttribute("weight", edge.TradeValue)))))));

        await Task.Run(() => gexf.Save(filePath));
    }

    private int GetColorR(StructuralPositionClass position)
    {
        return position switch
        {
            StructuralPositionClass.Center => 33,        // #2196F3 blue
            StructuralPositionClass.SemiPeriphery => 76, // #4CAF50 green
            StructuralPositionClass.Periphery => 255,    // #FF9800 orange
            _ => 128
        };
    }

    private int GetColorG(StructuralPositionClass position)
    {
        return position switch
        {
            StructuralPositionClass.Center => 150,       // #2196F3 blue
            StructuralPositionClass.SemiPeriphery => 175, // #4CAF50 green
            StructuralPositionClass.Periphery => 152,    // #FF9800 orange
            _ => 128
        };
    }

    private int GetColorB(StructuralPositionClass position)
    {
        return position switch
        {
            StructuralPositionClass.Center => 243,       // #2196F3 blue
            StructuralPositionClass.SemiPeriphery => 80, // #4CAF50 green
            StructuralPositionClass.Periphery => 0,      // #FF9800 orange
            _ => 128
        };
    }

    private async Task GenerateInteractiveHTML(
        TradeNetwork network,
        List<NetworkEdge> edges,
        string filePath,
        bool includeLabels)
    {
        // First, generate the Cytoscape JSON data
        var cytoscapeData = new
        {
            elements = new
            {
                nodes = network.Nodes.Select(node => new
                {
                    data = new
                    {
                        id = node.ISO3,
                        label = node.ISO3,
                        centrality = Math.Round(node.EigenvectorCentrality, 3),
                        position = node.StructuralPosition.ToString(),
                        exports = node.TotalExports,
                        imports = node.TotalImports,
                        degree = Math.Round(node.InDegreeCentrality + node.OutDegreeCentrality, 3)
                    }
                }).ToList(),
                edges = edges.Select(edge => new
                {
                    data = new
                    {
                        id = $"{edge.SourceISO3}-{edge.TargetISO3}",
                        source = edge.SourceISO3,
                        target = edge.TargetISO3,
                        weight = edge.TradeValue
                    }
                }).ToList()
            }
        };

        var jsonData = JsonSerializer.Serialize(cytoscapeData);

        var html = $@"<!DOCTYPE html>
<html>
<head>
    <title>Trade Network Visualization - Year {network.Year}</title>
    <meta charset=""utf-8"">
    <script src=""https://cdnjs.cloudflare.com/ajax/libs/cytoscape/3.26.0/cytoscape.min.js""></script>
    <style>
        body {{
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            margin: 0;
            padding: 0;
            background: #f5f5f5;
        }}
        #header {{
            background: #2196F3;
            color: white;
            padding: 20px;
            text-align: center;
        }}
        #container {{
            display: flex;
            height: calc(100vh - 80px);
        }}
        #cy {{
            flex: 1;
            background: white;
        }}
        #info {{
            width: 300px;
            background: white;
            padding: 20px;
            overflow-y: auto;
            border-left: 1px solid #ddd;
        }}
        .stat-box {{
            background: #f9f9f9;
            padding: 15px;
            margin: 10px 0;
            border-radius: 5px;
            border-left: 4px solid #2196F3;
        }}
        .stat-label {{
            font-weight: bold;
            color: #666;
            font-size: 12px;
        }}
        .stat-value {{
            font-size: 20px;
            color: #333;
            margin-top: 5px;
        }}
        .legend {{
            margin-top: 20px;
        }}
        .legend-item {{
            display: flex;
            align-items: center;
            margin: 8px 0;
        }}
        .legend-color {{
            width: 20px;
            height: 20px;
            border-radius: 50%;
            margin-right: 10px;
        }}
        .center {{ background: #2196F3; }}
        .semi {{ background: #4CAF50; }}
        .periphery {{ background: #FF9800; }}
        #node-info {{
            margin-top: 20px;
            padding-top: 20px;
            border-top: 2px solid #ddd;
        }}
        .node-detail {{
            margin: 5px 0;
            font-size: 14px;
        }}
        .node-detail strong {{
            color: #2196F3;
        }}
    </style>
</head>
<body>
    <div id=""header"">
        <h1>🌍 Global Trade Network Visualization</h1>
        <p>Year {network.Year} | {network.Nodes.Count} Countries | {edges.Count} Trade Flows</p>
    </div>

    <div id=""container"">
        <div id=""cy""></div>
        <div id=""info"">
            <h2>Network Statistics</h2>

            <div class=""stat-box"">
                <div class=""stat-label"">COUNTRIES</div>
                <div class=""stat-value"">{network.Nodes.Count}</div>
            </div>

            <div class=""stat-box"">
                <div class=""stat-label"">TRADE FLOWS</div>
                <div class=""stat-value"">{edges.Count:N0}</div>
            </div>

            <div class=""stat-box"">
                <div class=""stat-label"">NETWORK DENSITY</div>
                <div class=""stat-value"">{network.Density:F3}</div>
            </div>

            <div class=""legend"">
                <h3>Structural Positions</h3>
                <div class=""legend-item"">
                    <div class=""legend-color center""></div>
                    <span>Center ({network.Nodes.Count(n => n.StructuralPosition == StructuralPositionClass.Center)})</span>
                </div>
                <div class=""legend-item"">
                    <div class=""legend-color semi""></div>
                    <span>Semi-Periphery ({network.Nodes.Count(n => n.StructuralPosition == StructuralPositionClass.SemiPeriphery)})</span>
                </div>
                <div class=""legend-item"">
                    <div class=""legend-color periphery""></div>
                    <span>Periphery ({network.Nodes.Count(n => n.StructuralPosition == StructuralPositionClass.Periphery)})</span>
                </div>
            </div>

            <div id=""node-info"">
                <h3>Node Details</h3>
                <p style=""color: #999; font-size: 14px;"">Click on a country to see details</p>
            </div>
        </div>
    </div>

    <script>
        var networkData = {jsonData};

        var cy = cytoscape({{
            container: document.getElementById('cy'),

            elements: networkData.elements,

            style: [
                {{
                    selector: 'node',
                    style: {{
                        'background-color': function(ele) {{
                            var pos = ele.data('position');
                            if (pos === 'Center') return '#2196F3';
                            if (pos === 'SemiPeriphery') return '#4CAF50';
                            return '#FF9800';
                        }},
                        'width': function(ele) {{ return Math.max(20, ele.data('centrality') * 80); }},
                        'height': function(ele) {{ return Math.max(20, ele.data('centrality') * 80); }},
                        'label': 'data(label)',
                        'font-size': 10,
                        'text-valign': 'center',
                        'text-halign': 'center',
                        'color': '#000',
                        'text-outline-color': '#fff',
                        'text-outline-width': 2
                    }}
                }},
                {{
                    selector: 'edge',
                    style: {{
                        'width': function(ele) {{
                            var w = ele.data('weight');
                            return Math.max(0.5, Math.log(w) / 5);
                        }},
                        'line-color': '#999',
                        'target-arrow-color': '#999',
                        'target-arrow-shape': 'triangle',
                        'curve-style': 'bezier',
                        'opacity': 0.3,
                        'arrow-scale': 0.8
                    }}
                }},
                {{
                    selector: ':selected',
                    style: {{
                        'border-width': 3,
                        'border-color': '#000'
                    }}
                }}
            ],

            layout: {{
                name: 'cose',
                idealEdgeLength: 100,
                nodeOverlap: 20,
                refresh: 20,
                fit: true,
                padding: 30,
                randomize: false,
                componentSpacing: 100,
                nodeRepulsion: 400000,
                edgeElasticity: 100,
                nestingFactor: 5,
                gravity: 80,
                numIter: 1000,
                initialTemp: 200,
                coolingFactor: 0.95,
                minTemp: 1.0
            }}
        }});

        // Node click handler
        cy.on('tap', 'node', function(evt) {{
            var node = evt.target;
            var info = document.getElementById('node-info');

            var html = '<h3>Node Details</h3>';
            html += '<div class=""node-detail""><strong>Country:</strong> ' + node.data('id') + '</div>';
            html += '<div class=""node-detail""><strong>Position:</strong> ' + node.data('position') + '</div>';
            html += '<div class=""node-detail""><strong>Centrality:</strong> ' + node.data('centrality') + '</div>';
            html += '<div class=""node-detail""><strong>Degree:</strong> ' + node.data('degree') + '</div>';
            html += '<div class=""node-detail""><strong>Exports:</strong> $' + node.data('exports').toLocaleString() + '</div>';
            html += '<div class=""node-detail""><strong>Imports:</strong> $' + node.data('imports').toLocaleString() + '</div>';

            info.innerHTML = html;
        }});

        console.log('Network loaded: ' + cy.nodes().length + ' nodes, ' + cy.edges().length + ' edges');
    </script>
</body>
</html>";

        await File.WriteAllTextAsync(filePath, html);
    }
}
