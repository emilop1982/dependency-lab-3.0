using System.Text.RegularExpressions;
using ResearchAutomation.Agents.Core.Agents.Base;

namespace ResearchAutomation.Agents.Core.Agents.ReportingAgents;

/// <summary>
/// Agent responsible for parsing, structuring, and formatting citations in various academic styles
/// </summary>
public class CitationFormatterAgent : BaseAgent
{
    public override AgentType Type => AgentType.Reporting;

    public override IReadOnlyList<AgentCapability> Capabilities => new[]
    {
        AgentCapability.FormatCitations,
        AgentCapability.ParseReferences
    };

    public CitationFormatterAgent(ILogger<CitationFormatterAgent> logger)
        : base(logger, nameof(CitationFormatterAgent))
    {
    }

    protected override async Task<AgentResult> ExecuteTaskAsync(AgentTask task, CancellationToken cancellationToken)
    {
        try
        {
            var reportContent = GetParameter<string>(task, "reportContent", string.Empty);
            var citationStyle = GetParameter<string>(task, "citationStyle", "APA");

            if (string.IsNullOrEmpty(reportContent))
            {
                return AgentResult.Failure(task.TaskId, AgentId, "Report content is required");
            }

            _logger.LogInformation("CitationFormatterAgent formatting citations in {Style} style", citationStyle);

            // STEP 1: Extract references section from markdown
            var referencesText = ExtractReferencesSection(reportContent);
            if (string.IsNullOrEmpty(referencesText))
            {
                _logger.LogWarning("No references section found in report");
                return AgentResult.Success(task.TaskId, AgentId)
                    .WithData("formattedReferences", Array.Empty<FormattedReference>())
                    .WithData("bibliographyMarkdown", string.Empty);
            }

            // STEP 2: Parse individual citations
            var parsedCitations = ParseCitations(referencesText);
            _logger.LogInformation("Parsed {Count} citations from references section", parsedCitations.Count);

            // STEP 3: Format citations according to style
            var formattedReferences = FormatCitations(parsedCitations, citationStyle);

            // STEP 4: Generate bibliography markdown
            var bibliography = GenerateBibliography(formattedReferences, citationStyle);

            _logger.LogInformation("Successfully formatted {Count} citations in {Style} style",
                formattedReferences.Count, citationStyle);

            return AgentResult.Success(task.TaskId, AgentId)
                .WithData("formattedReferences", formattedReferences)
                .WithData("bibliographyMarkdown", bibliography)
                .WithData("citationStyle", citationStyle)
                .WithData("citationCount", formattedReferences.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error formatting citations");
            return AgentResult.Failure(task.TaskId, AgentId, ex.Message, ex);
        }
    }

    /// <summary>
    /// Extracts the "# References" section from markdown content
    /// </summary>
    private string ExtractReferencesSection(string markdown)
    {
        // Match "# References" section (case insensitive, can have ## or ###)
        var match = Regex.Match(markdown,
            @"^#{1,3}\s+References\s*$(.+?)(?=^#{1,3}\s+|\Z)",
            RegexOptions.Multiline | RegexOptions.IgnoreCase | RegexOptions.Singleline);

        return match.Success ? match.Groups[1].Value.Trim() : string.Empty;
    }

    /// <summary>
    /// Parses individual citation entries from the references text
    /// </summary>
    private List<ParsedCitation> ParseCitations(string referencesText)
    {
        var citations = new List<ParsedCitation>();
        var lines = referencesText.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        foreach (var line in lines)
        {
            var trimmed = line.Trim();
            if (string.IsNullOrWhiteSpace(trimmed)) continue;

            // Parse the citation line
            var citation = ParseCitationLine(trimmed);
            if (citation != null)
            {
                citations.Add(citation);
            }
        }

        return citations;
    }

    /// <summary>
    /// Parses a single citation line into structured components
    /// </summary>
    private ParsedCitation? ParseCitationLine(string citationText)
    {
        try
        {
            var citation = new ParsedCitation { RawText = citationText };

            // Extract year (look for year in parentheses or just a 4-digit number)
            var yearMatch = Regex.Match(citationText, @"\((\d{4})\)|\b(\d{4})\b");
            if (yearMatch.Success)
            {
                citation.Year = yearMatch.Groups[1].Success
                    ? yearMatch.Groups[1].Value
                    : yearMatch.Groups[2].Value;
            }

            // Extract authors (everything before the year)
            if (!string.IsNullOrEmpty(citation.Year))
            {
                var yearIndex = citationText.IndexOf(citation.Year);
                if (yearIndex > 0)
                {
                    var authorsText = citationText.Substring(0, yearIndex).Trim();
                    authorsText = authorsText.TrimEnd('(', ')', '.', ',').Trim();
                    citation.Authors = ParseAuthors(authorsText);
                }
            }

            // Extract title (text after year, before publisher/journal)
            // Title is often the text after year and before a period followed by a capital letter or publisher
            var titleMatch = Regex.Match(citationText,
                @"\d{4}\)?\.\s*([^.]+?\.|[^.]+?(?=\s+[A-Z][a-z]+:|\s+In\s+|$))");
            if (titleMatch.Success)
            {
                citation.Title = titleMatch.Groups[1].Value.Trim().TrimEnd('.');
            }

            // Determine type (book, article, working paper, etc.)
            citation.Type = DetermineReferenceType(citationText);

            // Extract publisher or journal
            if (citationText.Contains("Press"))
            {
                var publisherMatch = Regex.Match(citationText, @"([A-Za-z\s]+Press)");
                if (publisherMatch.Success)
                {
                    citation.Publisher = publisherMatch.Groups[1].Value.Trim();
                }
            }
            else if (citationText.Contains("Working Paper"))
            {
                citation.Publisher = "Working Paper";
                var wpMatch = Regex.Match(citationText, @"(CEPII|NBER|IMF|World Bank)\s+Working Paper\s+(\d{4}-\d+)");
                if (wpMatch.Success)
                {
                    citation.Publisher = $"{wpMatch.Groups[1].Value} Working Paper";
                    citation.IssueNumber = wpMatch.Groups[2].Value;
                }
            }

            // Extract DOI if present
            var doiMatch = Regex.Match(citationText, @"https?://doi\.org/([^\s]+)");
            if (doiMatch.Success)
            {
                citation.DOI = doiMatch.Groups[1].Value;
                citation.Url = doiMatch.Value;
            }

            // Extract URL if present (but not DOI)
            if (string.IsNullOrEmpty(citation.Url))
            {
                var urlMatch = Regex.Match(citationText, @"(https?://[^\s]+)");
                if (urlMatch.Success)
                {
                    citation.Url = urlMatch.Groups[1].Value;
                }
            }

            return citation;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to parse citation: {Citation}", citationText);
            return null;
        }
    }

    /// <summary>
    /// Parses author names from author text
    /// </summary>
    private List<string> ParseAuthors(string authorsText)
    {
        var authors = new List<string>();

        // Handle different author separators: &, and, ,
        var authorSeparators = new[] { " & ", " and " };
        var parts = authorsText.Split(authorSeparators, StringSplitOptions.RemoveEmptyEntries);

        foreach (var part in parts)
        {
            // Split by comma for multiple authors in one part
            var subParts = part.Split(',', StringSplitOptions.RemoveEmptyEntries);
            foreach (var subPart in subParts)
            {
                var trimmed = subPart.Trim();
                if (!string.IsNullOrEmpty(trimmed))
                {
                    authors.Add(trimmed);
                }
            }
        }

        return authors;
    }

    /// <summary>
    /// Determines the type of reference (book, article, working paper, etc.)
    /// </summary>
    private string DetermineReferenceType(string citationText)
    {
        if (citationText.Contains("Working Paper")) return "working_paper";
        if (citationText.Contains("Press")) return "book";
        if (citationText.Contains("Journal") || citationText.Contains("Review")) return "article";
        if (citationText.Contains("http")) return "website";
        if (citationText.Contains("United Nations") || citationText.Contains("World Bank")) return "report";

        return "unknown";
    }

    /// <summary>
    /// Formats citations according to the specified style
    /// </summary>
    private List<FormattedReference> FormatCitations(List<ParsedCitation> citations, string style)
    {
        return style.ToUpperInvariant() switch
        {
            "APA" => FormatAPA(citations),
            "CHICAGO" => FormatChicago(citations),
            "MLA" => FormatMLA(citations),
            "HARVARD" => FormatHarvard(citations),
            "IEEE" => FormatIEEE(citations),
            _ => FormatAPA(citations) // Default to APA
        };
    }

    /// <summary>
    /// Formats citations in APA style (7th edition)
    /// </summary>
    private List<FormattedReference> FormatAPA(List<ParsedCitation> citations)
    {
        var formatted = new List<FormattedReference>();
        int index = 1;

        foreach (var citation in citations)
        {
            var parts = new List<string>();

            // Authors (Last, F. M., & Last, F. M.)
            if (citation.Authors.Count > 0)
            {
                var authorsPart = FormatAuthorsAPA(citation.Authors);
                parts.Add(authorsPart);
            }

            // Year
            if (!string.IsNullOrEmpty(citation.Year))
            {
                parts.Add($"({citation.Year}).");
            }

            // Title (in italics for books, plain for articles)
            if (!string.IsNullOrEmpty(citation.Title))
            {
                var title = citation.Type == "book" ? $"*{citation.Title}*" : citation.Title;
                parts.Add(title + ".");
            }

            // Publisher or journal
            if (!string.IsNullOrEmpty(citation.Publisher))
            {
                parts.Add(citation.Publisher + ".");
            }

            // DOI or URL
            if (!string.IsNullOrEmpty(citation.DOI))
            {
                parts.Add($"https://doi.org/{citation.DOI}");
            }
            else if (!string.IsNullOrEmpty(citation.Url))
            {
                parts.Add(citation.Url);
            }

            formatted.Add(new FormattedReference
            {
                Id = $"ref-{index}",
                Citation = string.Join(" ", parts),
                Type = citation.Type,
                Url = citation.Url,
                Order = index++
            });
        }

        return formatted;
    }

    /// <summary>
    /// Formats authors for APA style
    /// </summary>
    private string FormatAuthorsAPA(List<string> authors)
    {
        if (authors.Count == 0) return string.Empty;
        if (authors.Count == 1) return authors[0];
        if (authors.Count == 2) return $"{authors[0]}, & {authors[1]}";

        // 3 or more authors
        var formatted = string.Join(", ", authors.Take(authors.Count - 1));
        formatted += $", & {authors.Last()}";
        return formatted;
    }

    /// <summary>
    /// Formats citations in Chicago style
    /// </summary>
    private List<FormattedReference> FormatChicago(List<ParsedCitation> citations)
    {
        var formatted = new List<FormattedReference>();
        int index = 1;

        foreach (var citation in citations)
        {
            // Chicago: Author. Title. Publisher, Year.
            var parts = new List<string>();

            if (citation.Authors.Count > 0)
            {
                parts.Add(string.Join(", ", citation.Authors) + ".");
            }

            if (!string.IsNullOrEmpty(citation.Title))
            {
                var title = citation.Type == "book" ? $"*{citation.Title}*" : $"\"{citation.Title}\"";
                parts.Add(title + ".");
            }

            if (!string.IsNullOrEmpty(citation.Publisher))
            {
                parts.Add(citation.Publisher + ",");
            }

            if (!string.IsNullOrEmpty(citation.Year))
            {
                parts.Add(citation.Year + ".");
            }

            formatted.Add(new FormattedReference
            {
                Id = $"ref-{index}",
                Citation = string.Join(" ", parts),
                Type = citation.Type,
                Url = citation.Url,
                Order = index++
            });
        }

        return formatted;
    }

    /// <summary>
    /// Formats citations in MLA style
    /// </summary>
    private List<FormattedReference> FormatMLA(List<ParsedCitation> citations)
    {
        var formatted = new List<FormattedReference>();
        int index = 1;

        foreach (var citation in citations)
        {
            // MLA: Author. Title. Publisher, Year.
            var parts = new List<string>();

            if (citation.Authors.Count > 0)
            {
                parts.Add(citation.Authors[0] + ".");
            }

            if (!string.IsNullOrEmpty(citation.Title))
            {
                parts.Add($"*{citation.Title}*.");
            }

            if (!string.IsNullOrEmpty(citation.Publisher))
            {
                parts.Add(citation.Publisher + ",");
            }

            if (!string.IsNullOrEmpty(citation.Year))
            {
                parts.Add(citation.Year + ".");
            }

            formatted.Add(new FormattedReference
            {
                Id = $"ref-{index}",
                Citation = string.Join(" ", parts),
                Type = citation.Type,
                Url = citation.Url,
                Order = index++
            });
        }

        return formatted;
    }

    /// <summary>
    /// Formats citations in Harvard style
    /// </summary>
    private List<FormattedReference> FormatHarvard(List<ParsedCitation> citations)
    {
        // Harvard is very similar to APA
        return FormatAPA(citations);
    }

    /// <summary>
    /// Formats citations in IEEE style
    /// </summary>
    private List<FormattedReference> FormatIEEE(List<ParsedCitation> citations)
    {
        var formatted = new List<FormattedReference>();
        int index = 1;

        foreach (var citation in citations)
        {
            // IEEE: [1] F. M. Last, "Title," Publisher, Year.
            var parts = new List<string>();

            parts.Add($"[{index}]");

            if (citation.Authors.Count > 0)
            {
                var initials = string.Join(", ", citation.Authors.Select(GetInitials));
                parts.Add(initials + ",");
            }

            if (!string.IsNullOrEmpty(citation.Title))
            {
                parts.Add($"\"{citation.Title}\",");
            }

            if (!string.IsNullOrEmpty(citation.Publisher))
            {
                parts.Add(citation.Publisher + ",");
            }

            if (!string.IsNullOrEmpty(citation.Year))
            {
                parts.Add(citation.Year + ".");
            }

            formatted.Add(new FormattedReference
            {
                Id = $"ref-{index}",
                Citation = string.Join(" ", parts),
                Type = citation.Type,
                Url = citation.Url,
                Order = index++
            });
        }

        return formatted;
    }

    /// <summary>
    /// Gets initials from author name for IEEE style
    /// </summary>
    private string GetInitials(string authorName)
    {
        var parts = authorName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0) return string.Empty;
        if (parts.Length == 1) return parts[0];

        var initials = string.Join(". ", parts.Take(parts.Length - 1).Select(p => p[0])) + ".";
        return $"{initials} {parts.Last()}";
    }

    /// <summary>
    /// Generates a formatted bibliography markdown section
    /// </summary>
    private string GenerateBibliography(List<FormattedReference> references, string style)
    {
        var lines = new List<string>
        {
            "# References",
            ""
        };

        foreach (var reference in references.OrderBy(r => r.Order))
        {
            lines.Add(reference.Citation);
            lines.Add(""); // Blank line between references
        }

        return string.Join("\n", lines);
    }
}

/// <summary>
/// Parsed citation with structured components
/// </summary>
public class ParsedCitation
{
    public string RawText { get; set; } = string.Empty;
    public List<string> Authors { get; set; } = new();
    public string Year { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Publisher { get; set; } = string.Empty;
    public string Type { get; set; } = "unknown";
    public string? DOI { get; set; }
    public string? Url { get; set; }
    public string? IssueNumber { get; set; }
}

/// <summary>
/// Formatted reference ready for output
/// </summary>
public class FormattedReference
{
    public string Id { get; set; } = string.Empty;
    public string Citation { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string? Url { get; set; }
    public int Order { get; set; }
}
