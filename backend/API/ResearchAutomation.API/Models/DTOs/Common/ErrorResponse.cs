namespace ResearchAutomation.API.Models.DTOs.Common;

/// <summary>
/// Standard error response for API errors
/// </summary>
public class ErrorResponse
{
    /// <summary>
    /// Error type/code
    /// </summary>
    public string Error { get; set; } = string.Empty;

    /// <summary>
    /// Human-readable error message
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Additional error details (optional)
    /// </summary>
    public string? Details { get; set; }

    /// <summary>
    /// Timestamp when error occurred
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Request path that caused the error
    /// </summary>
    public string? Path { get; set; }

    /// <summary>
    /// Validation errors (if applicable)
    /// </summary>
    public Dictionary<string, string[]>? ValidationErrors { get; set; }

    public ErrorResponse() { }

    public ErrorResponse(string error, string message)
    {
        Error = error;
        Message = message;
    }

    public ErrorResponse(string error, string message, string? details)
    {
        Error = error;
        Message = message;
        Details = details;
    }
}
