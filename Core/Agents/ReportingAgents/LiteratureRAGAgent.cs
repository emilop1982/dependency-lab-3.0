using Microsoft.Extensions.Logging;
using ResearchAutomation.Agents.Core.Agents.Base;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace ResearchAutomation.Agents.Core.Agents.ReportingAgents;

/// <summary>
/// Agent that retrieves relevant academic literature using the Literature RAG service
/// Performs semantic search on indexed PDF papers to support evidence-based reporting
/// </summary>
public class LiteratureRAGAgent : BaseAgent
{
    public override AgentType Type => AgentType.LiteratureRAGRetriever;

    public override IReadOnlyList<AgentCapability> Capabilities =>
        new List<AgentCapability>
        {
            AgentCapability.SearchLiterature,
            AgentCapability.RetrievePaperChunks
        };

    private readonly HttpClient _httpClient;
    private readonly string _literatureServiceUrl;

    public LiteratureRAGAgent(ILogger logger, string? serviceUrl = null)
        : base(logger, "LiteratureRAGAgent")
    {
        _httpClient = new HttpClient();
        _httpClient.Timeout = TimeSpan.FromSeconds(30);
        _literatureServiceUrl = serviceUrl ?? "http://localhost:8001";
    }

    protected override async Task<AgentResult> ExecuteTaskAsync(
        AgentTask task,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("LiteratureRAGAgent executing task: {TaskId}", task.TaskId);

        try
        {
            // Extract parameters from task
            var query = GetParameter<string>(task, "query")
                ?? throw new ArgumentException("Query is required");
            var topK = GetParameter<int>(task, "topK", 10);
            var category = GetParameter<string>(task, "category");
            var categories = GetParameter<string[]>(task, "categories");

            // Merge single category and multiple categories
            var categoriesToSearch = new List<string>();
            if (!string.IsNullOrEmpty(category))
                categoriesToSearch.Add(category);
            if (categories != null && categories.Length > 0)
                categoriesToSearch.AddRange(categories);

            _logger.LogInformation("Searching literature for: '{Query}' (top_k={TopK})", query, topK);
            if (categoriesToSearch.Count > 0)
            {
                _logger.LogInformation("Filtering by categories: {Categories}",
                    string.Join(", ", categoriesToSearch));
            }

            // If multiple categories, search each and merge results
            var allResults = new List<LiteratureSearchResult>();

            if (categoriesToSearch.Count == 0)
            {
                // No category filter - search all
                var searchResults = await SearchLiteratureAsync(query, topK, null, cancellationToken);
                if (searchResults != null)
                    allResults.AddRange(searchResults);
            }
            else
            {
                // Search each category
                var perCategoryTopK = Math.Max(1, topK / categoriesToSearch.Count);
                foreach (var cat in categoriesToSearch.Distinct())
                {
                    var catResults = await SearchLiteratureAsync(query, perCategoryTopK, cat, cancellationToken);
                    if (catResults != null)
                        allResults.AddRange(catResults);
                }
            }

            if (allResults.Count == 0)
            {
                _logger.LogWarning("No literature results found for query: '{Query}'", query);

                return AgentResult.Success(task.TaskId, AgentId)
                    .WithData("results", new List<LiteratureSearchResult>())
                    .WithData("count", 0)
                    .WithData("formattedContext", "");
            }

            // Sort by similarity and take top K
            var results = allResults
                .OrderByDescending(r => r.Similarity)
                .Take(topK)
                .ToList();

            _logger.LogInformation("Retrieved {Count} literature results from {Categories} categories",
                results.Count, categoriesToSearch.Count > 0 ? categoriesToSearch.Count : "all");

            // Format results as context for report generation
            var formattedContext = FormatLiteratureContext(results);

            return AgentResult.Success(task.TaskId, AgentId)
                .WithData("results", results)
                .WithData("count", results.Count)
                .WithData("formattedContext", formattedContext);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error while calling Literature RAG service");
            return AgentResult.Failure(
                task.TaskId,
                AgentId,
                $"Failed to connect to Literature RAG service at {_literatureServiceUrl}: {ex.Message}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during literature search");
            return AgentResult.Failure(task.TaskId, AgentId, ex.Message);
        }
    }

    /// <summary>
    /// Search literature with optional category filter
    /// </summary>
    private async Task<List<LiteratureSearchResult>?> SearchLiteratureAsync(
        string query,
        int topK,
        string? category,
        CancellationToken cancellationToken)
    {
        try
        {
            // Build search request
            var searchRequest = new
            {
                query = query,
                top_k = topK,
                filters = category != null ? new { category = category } : null
            };

            var jsonContent = JsonSerializer.Serialize(searchRequest);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            // Call Literature RAG service
            var response = await _httpClient.PostAsync(
                $"{_literatureServiceUrl}/search",
                content,
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("Literature search failed for category '{Category}': {StatusCode} - {Error}",
                    category ?? "all", response.StatusCode, errorContent);
                return null;
            }

            var responseJson = await response.Content.ReadAsStringAsync();
            var results = JsonSerializer.Deserialize<List<LiteratureSearchResult>>(responseJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return results;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error searching category '{Category}'", category ?? "all");
            return null;
        }
    }

    /// <summary>
    /// Format literature search results as structured context for report generation
    /// </summary>
    private string FormatLiteratureContext(List<LiteratureSearchResult> results)
    {
        var sb = new StringBuilder();
        sb.AppendLine("=== ACADEMIC LITERATURE CONTEXT ===");
        sb.AppendLine();
        sb.AppendLine($"Retrieved {results.Count} relevant academic sources:");
        sb.AppendLine();

        for (int i = 0; i < results.Count; i++)
        {
            var result = results[i];
            sb.AppendLine($"[{i + 1}] {result.Title}");
            sb.AppendLine($"    Authors: {result.Authors}");
            sb.AppendLine($"    Year: {result.Year} | Category: {result.Category} | Page: {result.Page}");
            sb.AppendLine($"    Similarity: {result.Similarity:F3}");
            sb.AppendLine($"    Content: {TruncateText(result.Text, 300)}");
            sb.AppendLine($"    Citation: {result.Citation}");
            sb.AppendLine();
        }

        sb.AppendLine("=== END ACADEMIC LITERATURE CONTEXT ===");
        return sb.ToString();
    }

    /// <summary>
    /// Truncate text to specified length with ellipsis
    /// </summary>
    private string TruncateText(string text, int maxLength)
    {
        if (string.IsNullOrEmpty(text) || text.Length <= maxLength)
            return text;

        return text.Substring(0, maxLength) + "...";
    }

    /// <summary>
    /// Check if Literature RAG service is available
    /// </summary>
    public async Task<bool> CheckServiceHealthAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync($"{_literatureServiceUrl}/health");
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    protected override async Task OnInitializeAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Initializing LiteratureRAGAgent, checking service at {Url}",
            _literatureServiceUrl);

        // Check if Literature RAG service is available
        var isHealthy = await CheckServiceHealthAsync();

        if (!isHealthy)
        {
            _logger.LogWarning(
                "Literature RAG service is not available at {Url}. Agent will still initialize but searches will fail until service is running.",
                _literatureServiceUrl);
        }
        else
        {
            _logger.LogInformation("Literature RAG service is healthy and ready");
        }
    }
}

/// <summary>
/// Model for literature search results from the Python service
/// </summary>
public class LiteratureSearchResult
{
    public string ChunkId { get; set; } = string.Empty;
    public string PaperId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Authors { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Category { get; set; } = string.Empty;
    public int Page { get; set; }
    public string Text { get; set; } = string.Empty;
    public double Similarity { get; set; }
    public string? Citation { get; set; }
}
