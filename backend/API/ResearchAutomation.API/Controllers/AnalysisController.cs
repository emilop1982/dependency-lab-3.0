using Microsoft.AspNetCore.Mvc;
using ResearchAutomation.API.Models.DTOs.Common;
using System.Text.Json;

namespace ResearchAutomation.API.Controllers;

/// <summary>
/// Controller for managing saved analysis results
/// Allows listing, viewing, and deleting analysis outputs
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AnalysisController : ControllerBase
{
    private readonly ILogger<AnalysisController> _logger;
    private readonly string _outputDirectory;

    public AnalysisController(ILogger<AnalysisController> logger)
    {
        _logger = logger;
        _outputDirectory = Path.Combine(Directory.GetCurrentDirectory(), "../../Data/output");

        // Ensure output directory exists
        if (!Directory.Exists(_outputDirectory))
        {
            Directory.CreateDirectory(_outputDirectory);
        }
    }

    /// <summary>
    /// List all available analysis results
    /// </summary>
    /// <response code="200">List of available analyses</response>
    [HttpGet("list")]
    [ProducesResponseType(typeof(AnalysisListResponse), 200)]
    public ActionResult<AnalysisListResponse> ListAnalyses()
    {
        try
        {
            _logger.LogInformation("Listing all available analyses from {Directory}", _outputDirectory);

            var analyses = new List<AnalysisSummary>();

            // Scan for different types of analysis files
            var patterns = new[]
            {
                ("network_results_*.json", "Network"),
                ("econometric_results_*.json", "Econometric"),
                ("sdi_analysis_*.json", "SDI"),
                ("ols_results_*.json", "OLS"),
                ("panel_results_*.json", "Panel")
            };

            foreach (var (pattern, type) in patterns)
            {
                var files = Directory.GetFiles(_outputDirectory, pattern);

                foreach (var file in files)
                {
                    var fileInfo = new FileInfo(file);
                    var fileName = Path.GetFileNameWithoutExtension(file);

                    // Extract ID from filename (everything after the type prefix)
                    var id = fileName.Contains('_')
                        ? fileName.Substring(fileName.IndexOf('_') + 1)
                        : fileName;

                    // Try to read basic metadata
                    var metadata = GetAnalysisMetadata(file, type);

                    analyses.Add(new AnalysisSummary
                    {
                        Id = id,
                        Type = type,
                        FilePath = file,
                        FileName = fileInfo.Name,
                        CreatedAt = fileInfo.CreationTime,
                        SizeBytes = fileInfo.Length,
                        Metadata = metadata
                    });
                }
            }

            // Sort by creation time descending (newest first)
            analyses = analyses.OrderByDescending(a => a.CreatedAt).ToList();

            _logger.LogInformation("Found {Count} analysis results", analyses.Count);

            return Ok(new AnalysisListResponse
            {
                TotalCount = analyses.Count,
                Analyses = analyses.ToArray()
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing analyses");
            return StatusCode(500, new ErrorResponse(
                "ListAnalysisError",
                "Failed to list analyses",
                ex.Message));
        }
    }

    /// <summary>
    /// Get details of a specific analysis
    /// </summary>
    /// <param name="id">Analysis ID</param>
    /// <param name="type">Analysis type (Network, Econometric, SDI, etc.)</param>
    /// <response code="200">Analysis details</response>
    /// <response code="404">Analysis not found</response>
    [HttpGet("{type}/{id}")]
    [ProducesResponseType(typeof(object), 200)]
    [ProducesResponseType(typeof(ErrorResponse), 404)]
    public ActionResult GetAnalysis(string type, string id)
    {
        try
        {
            _logger.LogInformation("Retrieving {Type} analysis {Id}", type, id);

            var fileName = GetFileNameForType(type, id);
            var filePath = Path.Combine(_outputDirectory, fileName);

            if (!System.IO.File.Exists(filePath))
            {
                return NotFound(new ErrorResponse(
                    "AnalysisNotFound",
                    $"Analysis {id} of type {type} not found",
                    $"File {fileName} does not exist"));
            }

            var json = System.IO.File.ReadAllText(filePath);
            var data = JsonSerializer.Deserialize<object>(json);

            return Ok(data);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving analysis {Type}/{Id}", type, id);
            return StatusCode(500, new ErrorResponse(
                "GetAnalysisError",
                "Failed to retrieve analysis",
                ex.Message));
        }
    }

    /// <summary>
    /// Delete a specific analysis
    /// </summary>
    /// <param name="id">Analysis ID</param>
    /// <param name="type">Analysis type</param>
    /// <response code="200">Analysis deleted successfully</response>
    /// <response code="404">Analysis not found</response>
    [HttpDelete("{type}/{id}")]
    [ProducesResponseType(typeof(SuccessResponse), 200)]
    [ProducesResponseType(typeof(ErrorResponse), 404)]
    public ActionResult DeleteAnalysis(string type, string id)
    {
        try
        {
            _logger.LogInformation("Deleting {Type} analysis {Id}", type, id);

            var fileName = GetFileNameForType(type, id);
            var filePath = Path.Combine(_outputDirectory, fileName);

            if (!System.IO.File.Exists(filePath))
            {
                return NotFound(new ErrorResponse(
                    "AnalysisNotFound",
                    $"Analysis {id} of type {type} not found",
                    $"File {fileName} does not exist"));
            }

            System.IO.File.Delete(filePath);

            _logger.LogInformation("Successfully deleted {Type} analysis {Id}", type, id);

            return Ok(new SuccessResponse
            {
                Message = $"Analysis {id} deleted successfully",
                Data = new { type, id, deletedFile = fileName }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting analysis {Type}/{Id}", type, id);
            return StatusCode(500, new ErrorResponse(
                "DeleteAnalysisError",
                "Failed to delete analysis",
                ex.Message));
        }
    }

    /// <summary>
    /// Clear all analyses (delete all saved results)
    /// </summary>
    /// <response code="200">All analyses cleared</response>
    [HttpDelete("clear")]
    [ProducesResponseType(typeof(SuccessResponse), 200)]
    public ActionResult ClearAllAnalyses()
    {
        try
        {
            _logger.LogWarning("Clearing ALL analyses from {Directory}", _outputDirectory);

            var patterns = new[] { "*.json" };
            var deletedCount = 0;

            foreach (var pattern in patterns)
            {
                var files = Directory.GetFiles(_outputDirectory, pattern);
                foreach (var file in files)
                {
                    // Only delete analysis results, not other files
                    var fileName = Path.GetFileName(file);
                    if (fileName.Contains("_results_") ||
                        fileName.Contains("_analysis_") ||
                        fileName.StartsWith("ols_") ||
                        fileName.StartsWith("panel_"))
                    {
                        System.IO.File.Delete(file);
                        deletedCount++;
                    }
                }
            }

            _logger.LogInformation("Successfully deleted {Count} analysis files", deletedCount);

            return Ok(new SuccessResponse
            {
                Message = $"Cleared {deletedCount} analysis results",
                Data = new { deletedCount }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error clearing analyses");
            return StatusCode(500, new ErrorResponse(
                "ClearAnalysesError",
                "Failed to clear analyses",
                ex.Message));
        }
    }

    // Helper methods

    private Dictionary<string, object> GetAnalysisMetadata(string filePath, string type)
    {
        try
        {
            var json = System.IO.File.ReadAllText(filePath);
            var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var metadata = new Dictionary<string, object>();

            // Extract common metadata based on type
            switch (type)
            {
                case "Network":
                    if (root.TryGetProperty("nodeCount", out var nodeCount))
                        metadata["nodeCount"] = nodeCount.GetInt32();
                    if (root.TryGetProperty("edgeCount", out var edgeCount))
                        metadata["edgeCount"] = edgeCount.GetInt32();
                    if (root.TryGetProperty("year", out var year))
                        metadata["year"] = year.GetInt32();
                    break;

                case "Econometric":
                case "OLS":
                case "Panel":
                    if (root.TryGetProperty("model", out var model))
                        metadata["model"] = model.GetString() ?? "";
                    if (root.TryGetProperty("observations", out var obs))
                        metadata["observations"] = obs.GetInt32();
                    if (root.TryGetProperty("rSquared", out var r2))
                        metadata["rSquared"] = Math.Round(r2.GetDouble(), 4);
                    break;

                case "SDI":
                    if (root.TryGetProperty("countries", out var countries))
                    {
                        if (countries.ValueKind == JsonValueKind.Array)
                            metadata["countryCount"] = countries.GetArrayLength();
                    }
                    if (root.TryGetProperty("year", out var sdiYear))
                        metadata["year"] = sdiYear.GetInt32();
                    break;
            }

            return metadata;
        }
        catch
        {
            return new Dictionary<string, object>();
        }
    }

    private string GetFileNameForType(string type, string id)
    {
        return type.ToLower() switch
        {
            "network" => $"network_results_{id}.json",
            "econometric" => $"econometric_results_{id}.json",
            "sdi" => $"sdi_analysis_{id}.json",
            "ols" => $"ols_results_{id}.json",
            "panel" => $"panel_results_{id}.json",
            _ => $"{type.ToLower()}_results_{id}.json"
        };
    }
}

// DTOs

public class AnalysisListResponse
{
    public int TotalCount { get; set; }
    public AnalysisSummary[] Analyses { get; set; } = Array.Empty<AnalysisSummary>();
}

public class AnalysisSummary
{
    public string Id { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public long SizeBytes { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
}

public class SuccessResponse
{
    public string Message { get; set; } = string.Empty;
    public object? Data { get; set; }
}
