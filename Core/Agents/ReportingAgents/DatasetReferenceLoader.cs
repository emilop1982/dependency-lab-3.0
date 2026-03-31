using Microsoft.Extensions.Logging;
using System.Text;

namespace ResearchAutomation.Agents.Core.Agents.ReportingAgents;

/// <summary>
/// Loads YAML dataset references to provide methodological context for AI reports.
/// This is the knowledge base that explains SDI, BACI, Network Analysis, etc.
/// </summary>
public class DatasetReferenceLoader
{
    private readonly ILogger _logger;
    private readonly string _referencesPath;

    public DatasetReferenceLoader(ILogger logger)
    {
        _logger = logger;

        // Path to dataset references directory
        _referencesPath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "..", "..", "Data", "literature", "dataset_references"
        );

        _logger.LogInformation("DatasetReferenceLoader initialized. References path: {Path}", _referencesPath);
    }

    /// <summary>
    /// Get methodology context based on report topic.
    /// Intelligently selects which YAML references to load.
    /// </summary>
    public async Task<string> GetMethodologyContext(
        string topic,
        string reportType,
        string[] dataSources)
    {
        _logger.LogInformation("Building methodology context for topic: {Topic}", topic);

        var context = new StringBuilder();
        var loadedReferences = new List<string>();

        // Always include MACRODATABASE for variable definitions
        if (await LoadReference(context, "MACRODATABASE_reference.yaml"))
        {
            loadedReferences.Add("MACRODATABASE");
        }

        // SDI analysis
        if (ContainsKeywords(topic, new[] { "sdi", "dependencia", "dependency", "estructural", "structural" }))
        {
            if (await LoadReference(context, "SDI_reference.yaml"))
            {
                loadedReferences.Add("SDI");
            }
        }

        // Network analysis
        if (ContainsKeywords(topic, new[] { "red", "network", "centralidad", "centrality", "comunidad", "community" }))
        {
            if (await LoadReference(context, "NETWORK_ANALYSIS_reference.yaml"))
            {
                loadedReferences.Add("NETWORK_ANALYSIS");
            }
        }

        // Trade / Commerce
        if (ContainsKeywords(topic, new[] { "comercio", "trade", "exportacion", "export", "importacion", "import", "baci" }))
        {
            if (await LoadReference(context, "BACI_reference.yaml"))
            {
                loadedReferences.Add("BACI");
            }
        }

        // Econometric models
        if (ContainsKeywords(topic, new[] { "econometric", "econométric", "modelo", "model", "regression", "regresión", "gravity", "panel" }) ||
            reportType == "TechnicalReport")
        {
            if (await LoadReference(context, "ECONOMETRIC_MODELS_reference.yaml"))
            {
                loadedReferences.Add("ECONOMETRIC_MODELS");
            }
        }

        _logger.LogInformation("Loaded {Count} methodology references: {References}",
            loadedReferences.Count, string.Join(", ", loadedReferences));

        return context.ToString();
    }

    /// <summary>
    /// Load a specific reference file
    /// </summary>
    private async Task<bool> LoadReference(StringBuilder context, string filename)
    {
        try
        {
            var fullPath = Path.Combine(_referencesPath, filename);

            if (!File.Exists(fullPath))
            {
                _logger.LogWarning("Reference file not found: {Path}", fullPath);
                return false;
            }

            var content = await File.ReadAllTextAsync(fullPath);

            context.AppendLine();
            context.AppendLine($"# ========================================");
            context.AppendLine($"# METHODOLOGY REFERENCE: {Path.GetFileNameWithoutExtension(filename)}");
            context.AppendLine($"# ========================================");
            context.AppendLine();
            context.AppendLine(content);
            context.AppendLine();

            _logger.LogDebug("Loaded reference: {Filename} ({Length} chars)",
                filename, content.Length);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading reference file: {Filename}", filename);
            return false;
        }
    }

    /// <summary>
    /// Load all available references (for comprehensive reports)
    /// </summary>
    public async Task<string> GetAllReferences()
    {
        var context = new StringBuilder();

        await LoadReference(context, "SDI_reference.yaml");
        await LoadReference(context, "MACRODATABASE_reference.yaml");
        await LoadReference(context, "BACI_reference.yaml");
        await LoadReference(context, "NETWORK_ANALYSIS_reference.yaml");
        await LoadReference(context, "ECONOMETRIC_MODELS_reference.yaml");

        return context.ToString();
    }

    /// <summary>
    /// Get summary context (lighter weight, just key definitions)
    /// </summary>
    public async Task<string> GetSummaryContext(string topic)
    {
        // For now, same as full context
        // In future, could extract just "summary" sections from YAML
        return await GetMethodologyContext(topic, "Standard", Array.Empty<string>());
    }

    /// <summary>
    /// Check if topic contains any of the keywords
    /// </summary>
    private bool ContainsKeywords(string text, string[] keywords)
    {
        var lowerText = text.ToLowerInvariant();
        return keywords.Any(k => lowerText.Contains(k.ToLowerInvariant()));
    }

    /// <summary>
    /// List available references
    /// </summary>
    public string[] GetAvailableReferences()
    {
        if (!Directory.Exists(_referencesPath))
        {
            _logger.LogWarning("References directory not found: {Path}", _referencesPath);
            return Array.Empty<string>();
        }

        return Directory.GetFiles(_referencesPath, "*_reference.yaml")
            .Select(f => Path.GetFileName(f))
            .ToArray();
    }
}
