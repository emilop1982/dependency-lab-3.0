using ResearchAutomation.Agents.Core.Agents.Base;
using ResearchAutomation.Agents.Models.Network;
using Microsoft.Extensions.Logging;
using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;

namespace ResearchAutomation.Agents.Core.Agents.NetworkAgents;

/// <summary>
/// Agent responsible for classifying HS6 products according to Lall (2000) technological classification
/// Categories: Primary Products, Resource-Based, Low-Tech, Medium-Tech, High-Tech
/// Aggregates trade flows by technology category
/// Generates lall_classification_hs92.csv
/// NO MOCKS - Real classification only
/// </summary>
public class LallClassifierAgent : BaseAgent
{
    public override AgentType Type => AgentType.DataTransformer;

    public override IReadOnlyList<AgentCapability> Capabilities =>
        new List<AgentCapability>
        {
            AgentCapability.TransformData
        };

    // Lall classification mapping (HS2 level)
    private readonly Dictionary<string, LallCategory> _hs2ToLall = new()
    {
        // Primary Products (PP) - Level 1 - HS 01-27
        { "01", LallCategory.PrimaryProducts }, { "02", LallCategory.PrimaryProducts },
        { "03", LallCategory.PrimaryProducts }, { "04", LallCategory.PrimaryProducts },
        { "05", LallCategory.PrimaryProducts }, { "06", LallCategory.PrimaryProducts },
        { "07", LallCategory.PrimaryProducts }, { "08", LallCategory.PrimaryProducts },
        { "09", LallCategory.PrimaryProducts }, { "10", LallCategory.PrimaryProducts },
        { "11", LallCategory.PrimaryProducts }, { "12", LallCategory.PrimaryProducts },
        { "13", LallCategory.PrimaryProducts }, { "14", LallCategory.PrimaryProducts },
        { "15", LallCategory.PrimaryProducts }, { "16", LallCategory.PrimaryProducts },
        { "17", LallCategory.PrimaryProducts }, { "18", LallCategory.PrimaryProducts },
        { "19", LallCategory.PrimaryProducts }, { "20", LallCategory.PrimaryProducts },
        { "21", LallCategory.PrimaryProducts }, { "22", LallCategory.PrimaryProducts },
        { "23", LallCategory.PrimaryProducts }, { "24", LallCategory.PrimaryProducts },
        { "25", LallCategory.PrimaryProducts }, { "26", LallCategory.PrimaryProducts },
        { "27", LallCategory.PrimaryProducts },

        // Resource-Based Manufactures (RB) - Level 2 - HS 28-49
        { "28", LallCategory.ResourceBased }, { "29", LallCategory.ResourceBased },
        { "30", LallCategory.ResourceBased }, { "31", LallCategory.ResourceBased },
        { "32", LallCategory.ResourceBased }, { "33", LallCategory.ResourceBased },
        { "34", LallCategory.ResourceBased }, { "35", LallCategory.ResourceBased },
        { "36", LallCategory.ResourceBased }, { "37", LallCategory.ResourceBased },
        { "38", LallCategory.ResourceBased }, { "39", LallCategory.ResourceBased },
        { "40", LallCategory.ResourceBased }, { "41", LallCategory.ResourceBased },
        { "42", LallCategory.ResourceBased }, { "43", LallCategory.ResourceBased },
        { "44", LallCategory.ResourceBased }, { "45", LallCategory.ResourceBased },
        { "46", LallCategory.ResourceBased }, { "47", LallCategory.ResourceBased },
        { "48", LallCategory.ResourceBased }, { "49", LallCategory.ResourceBased },

        // Low Technology (LT) - Level 3 - HS 50-67
        { "50", LallCategory.LowTechnology }, { "51", LallCategory.LowTechnology },
        { "52", LallCategory.LowTechnology }, { "53", LallCategory.LowTechnology },
        { "54", LallCategory.LowTechnology }, { "55", LallCategory.LowTechnology },
        { "56", LallCategory.LowTechnology }, { "57", LallCategory.LowTechnology },
        { "58", LallCategory.LowTechnology }, { "59", LallCategory.LowTechnology },
        { "60", LallCategory.LowTechnology }, { "61", LallCategory.LowTechnology },
        { "62", LallCategory.LowTechnology }, { "63", LallCategory.LowTechnology },
        { "64", LallCategory.LowTechnology }, { "65", LallCategory.LowTechnology },
        { "66", LallCategory.LowTechnology }, { "67", LallCategory.LowTechnology },

        // Medium Technology (MT) - Level 4 - HS 68-83
        { "68", LallCategory.MediumTechnology }, { "69", LallCategory.MediumTechnology },
        { "70", LallCategory.MediumTechnology }, { "71", LallCategory.MediumTechnology },
        { "72", LallCategory.MediumTechnology }, { "73", LallCategory.MediumTechnology },
        { "74", LallCategory.MediumTechnology }, { "75", LallCategory.MediumTechnology },
        { "76", LallCategory.MediumTechnology }, { "77", LallCategory.MediumTechnology },
        { "78", LallCategory.MediumTechnology }, { "79", LallCategory.MediumTechnology },
        { "80", LallCategory.MediumTechnology }, { "81", LallCategory.MediumTechnology },
        { "82", LallCategory.MediumTechnology }, { "83", LallCategory.MediumTechnology },

        // High Technology (HT) - Level 5 - HS 84-90
        // Note: Not all of 84-90 are high-tech, but this is a simplification
        // More detailed classification would require HS6 level mapping
        { "84", LallCategory.HighTechnology }, { "85", LallCategory.HighTechnology },
        { "86", LallCategory.MediumTechnology }, { "87", LallCategory.MediumTechnology },
        { "88", LallCategory.HighTechnology }, { "89", LallCategory.MediumTechnology },
        { "90", LallCategory.HighTechnology },

        // Remaining chapters - assign to appropriate categories
        { "91", LallCategory.LowTechnology }, { "92", LallCategory.LowTechnology },
        { "93", LallCategory.MediumTechnology }, { "94", LallCategory.LowTechnology },
        { "95", LallCategory.LowTechnology }, { "96", LallCategory.LowTechnology },
        { "97", LallCategory.LowTechnology }
    };

    public LallClassifierAgent(ILogger logger)
        : base(logger, "LallClassifier")
    {
    }

    protected override async Task<AgentResult> ExecuteTaskAsync(AgentTask task, CancellationToken cancellationToken)
    {
        var startTime = DateTime.UtcNow;

        try
        {
            _logger.LogInformation("🏭 LallClassifierAgent starting product classification");

            // Extract parameters
            var flows = GetParameter<List<BACITradeFlow>>(task, "flows");
            var classificationFilePath = GetParameter<string>(task, "classificationFile");
            var outputPath = GetParameter<string>(task, "outputPath")
                ?? "Data/baci/mappings/lall_classification_hs92.csv";

            if (flows == null || !flows.Any())
            {
                return AgentResult.Failure(
                    task.TaskId,
                    AgentId,
                    "No trade flows provided for classification");
            }

            _logger.LogInformation($"Classifying {flows.Count:N0} trade flows");

            // Load custom classification if provided
            Dictionary<string, LallCategory>? customClassification = null;
            if (!string.IsNullOrEmpty(classificationFilePath) && File.Exists(classificationFilePath))
            {
                customClassification = await LoadCustomClassificationAsync(classificationFilePath, cancellationToken);
                _logger.LogInformation($"Loaded {customClassification.Count} custom product classifications");
            }

            // Classify flows
            var classifications = ClassifyFlows(flows, customClassification);
            _logger.LogInformation($"✅ Created {classifications.Count} product classifications");

            // Aggregate by technology category
            var aggregated = AggregateByTechnology(flows, customClassification);

            // Calculate statistics
            var stats = CalculateStatistics(classifications, aggregated);

            // Write output file if path provided
            if (!string.IsNullOrEmpty(outputPath))
            {
                await WriteClassificationFileAsync(outputPath, classifications, cancellationToken);
                _logger.LogInformation($"Wrote classification file to: {outputPath}");
            }

            // Create result
            var result = AgentResult.Success(task.TaskId, AgentId)
                .WithData("classifications", classifications)
                .WithData("aggregated", aggregated)
                .WithData("stats", stats);

            result.Metadata["outputPath"] = outputPath ?? "";
            result.Metadata["productCount"] = classifications.Count.ToString();
            result.Metadata["duration"] = (DateTime.UtcNow - startTime).TotalSeconds.ToString("F3");

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error classifying products");
            return AgentResult.Failure(task.TaskId, AgentId, $"Classification failed: {ex.Message}", ex);
        }
    }

    private async Task<Dictionary<string, LallCategory>> LoadCustomClassificationAsync(
        string filePath,
        CancellationToken cancellationToken)
    {
        var classification = new Dictionary<string, LallCategory>();

        using var reader = new StreamReader(filePath);
        using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            MissingFieldFound = null
        });

        await csv.ReadAsync();
        csv.ReadHeader();

        while (await csv.ReadAsync())
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                var productCode = csv.GetField<string>(0) ?? "";
                var category = csv.GetField<string>(1) ?? "";

                if (!string.IsNullOrEmpty(productCode) && Enum.TryParse<LallCategory>(category, out var lallCategory))
                {
                    classification[productCode] = lallCategory;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"Error parsing classification line: {ex.Message}");
            }
        }

        return classification;
    }

    private List<ProductClassification> ClassifyFlows(
        List<BACITradeFlow> flows,
        Dictionary<string, LallCategory>? customClassification)
    {
        var productStats = new Dictionary<string, ProductStats>();

        // Aggregate by product
        foreach (var flow in flows)
        {
            if (!productStats.ContainsKey(flow.ProductCode))
            {
                productStats[flow.ProductCode] = new ProductStats
                {
                    ProductCode = flow.ProductCode,
                    TotalValue = 0,
                    FlowCount = 0
                };
            }

            productStats[flow.ProductCode].TotalValue += flow.ValueUSD;
            productStats[flow.ProductCode].FlowCount++;
        }

        // Create classifications
        var classifications = new List<ProductClassification>();

        foreach (var (productCode, stats) in productStats)
        {
            var category = GetLallCategory(productCode, customClassification);
            var level = GetTechLevel(category);

            classifications.Add(new ProductClassification
            {
                ProductCode = productCode,
                LallCategory = category,
                TechnologyLevel = level,
                TotalTradeValue = stats.TotalValue,
                FlowCount = stats.FlowCount,
                CategoryName = GetCategoryName(category)
            });
        }

        return classifications.OrderBy(c => c.ProductCode).ToList();
    }

    private LallCategory GetLallCategory(string productCode, Dictionary<string, LallCategory>? customClassification)
    {
        // Try custom classification first
        if (customClassification != null && customClassification.TryGetValue(productCode, out var custom))
        {
            return custom;
        }

        // Use HS2 (first 2 digits) mapping
        if (productCode.Length >= 2)
        {
            var hs2 = productCode.Substring(0, 2);
            if (_hs2ToLall.TryGetValue(hs2, out var category))
            {
                return category;
            }
        }

        // Default to Primary Products if unknown
        _logger.LogWarning($"Unknown HS2 code for product {productCode}, defaulting to PrimaryProducts");
        return LallCategory.PrimaryProducts;
    }

    private int GetTechLevel(LallCategory category)
    {
        return category switch
        {
            LallCategory.PrimaryProducts => 1,
            LallCategory.ResourceBased => 2,
            LallCategory.LowTechnology => 3,
            LallCategory.MediumTechnology => 4,
            LallCategory.HighTechnology => 5,
            _ => 1
        };
    }

    private string GetCategoryName(LallCategory category)
    {
        return category switch
        {
            LallCategory.PrimaryProducts => "Primary Products",
            LallCategory.ResourceBased => "Resource-Based Manufactures",
            LallCategory.LowTechnology => "Low Technology",
            LallCategory.MediumTechnology => "Medium Technology",
            LallCategory.HighTechnology => "High Technology",
            _ => "Unknown"
        };
    }

    private Dictionary<LallCategory, TechnologyAggregate> AggregateByTechnology(
        List<BACITradeFlow> flows,
        Dictionary<string, LallCategory>? customClassification)
    {
        var aggregates = new Dictionary<LallCategory, TechnologyAggregate>();

        foreach (var category in Enum.GetValues<LallCategory>())
        {
            aggregates[category] = new TechnologyAggregate
            {
                Category = category,
                CategoryName = GetCategoryName(category),
                TechnologyLevel = GetTechLevel(category),
                TotalValue = 0,
                FlowCount = 0,
                ProductCount = 0
            };
        }

        var productsByCategory = new Dictionary<LallCategory, HashSet<string>>();
        foreach (var category in Enum.GetValues<LallCategory>())
        {
            productsByCategory[category] = new HashSet<string>();
        }

        foreach (var flow in flows)
        {
            var category = GetLallCategory(flow.ProductCode, customClassification);

            aggregates[category].TotalValue += flow.ValueUSD;
            aggregates[category].FlowCount++;
            productsByCategory[category].Add(flow.ProductCode);
        }

        foreach (var category in Enum.GetValues<LallCategory>())
        {
            aggregates[category].ProductCount = productsByCategory[category].Count;
        }

        return aggregates;
    }

    private Dictionary<string, object> CalculateStatistics(
        List<ProductClassification> classifications,
        Dictionary<LallCategory, TechnologyAggregate> aggregated)
    {
        var totalValue = aggregated.Values.Sum(a => a.TotalValue);

        var stats = new Dictionary<string, object>
        {
            ["totalProducts"] = classifications.Count,
            ["totalValue"] = totalValue
        };

        foreach (var (category, agg) in aggregated)
        {
            var prefix = category.ToString();
            stats[$"{prefix}_products"] = agg.ProductCount;
            stats[$"{prefix}_value"] = agg.TotalValue;
            stats[$"{prefix}_share"] = totalValue > 0 ? (agg.TotalValue / totalValue * 100.0) : 0.0;
        }

        return stats;
    }

    private async Task WriteClassificationFileAsync(
        string outputPath,
        List<ProductClassification> classifications,
        CancellationToken cancellationToken)
    {
        // Ensure output directory exists
        var directory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        using var writer = new StreamWriter(outputPath);
        using var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true
        });

        // Write header
        csv.WriteField("ProductCode");
        csv.WriteField("LallCategory");
        csv.WriteField("CategoryName");
        csv.WriteField("TechnologyLevel");
        csv.WriteField("TotalTradeValue");
        csv.WriteField("FlowCount");
        await csv.NextRecordAsync();

        // Write data
        foreach (var classification in classifications)
        {
            cancellationToken.ThrowIfCancellationRequested();

            csv.WriteField(classification.ProductCode);
            csv.WriteField(classification.LallCategory.ToString());
            csv.WriteField(classification.CategoryName);
            csv.WriteField(classification.TechnologyLevel);
            csv.WriteField(classification.TotalTradeValue.ToString("F2", CultureInfo.InvariantCulture));
            csv.WriteField(classification.FlowCount);
            await csv.NextRecordAsync();
        }
    }

    // Helper classes
    private class ProductStats
    {
        public string ProductCode { get; set; } = "";
        public double TotalValue { get; set; }
        public int FlowCount { get; set; }
    }

    private class ProductClassification
    {
        public string ProductCode { get; set; } = "";
        public LallCategory LallCategory { get; set; }
        public string CategoryName { get; set; } = "";
        public int TechnologyLevel { get; set; }
        public double TotalTradeValue { get; set; }
        public int FlowCount { get; set; }
    }

    private class TechnologyAggregate
    {
        public LallCategory Category { get; set; }
        public string CategoryName { get; set; } = "";
        public int TechnologyLevel { get; set; }
        public double TotalValue { get; set; }
        public int FlowCount { get; set; }
        public int ProductCount { get; set; }
    }
}
