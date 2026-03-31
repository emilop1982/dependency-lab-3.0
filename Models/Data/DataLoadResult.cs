namespace ResearchAutomation.Agents.Models.Data;

/// <summary>
/// Result of data loading operation with detailed metadata
/// </summary>
public class DataLoadResult
{
    /// <summary>
    /// The loaded dataframe
    /// </summary>
    public DataFrame DataFrame { get; set; } = new();

    /// <summary>
    /// Total rows in the source file (before filtering)
    /// </summary>
    public int TotalRowsInSource { get; set; }

    /// <summary>
    /// Rows loaded after filtering
    /// </summary>
    public int LoadedRows { get; set; }

    /// <summary>
    /// Rows skipped due to filters or errors
    /// </summary>
    public int SkippedRows { get; set; }

    /// <summary>
    /// Columns detected in the source
    /// </summary>
    public List<string> ColumnNames { get; set; } = new();

    /// <summary>
    /// Countries found in the data
    /// </summary>
    public List<string> CountriesFound { get; set; } = new();

    /// <summary>
    /// Year range in the loaded data
    /// </summary>
    public (int Min, int Max)? YearRange { get; set; }

    /// <summary>
    /// Encoding used to read the file
    /// </summary>
    public string EncodingUsed { get; set; } = "UTF-8";

    /// <summary>
    /// Warnings encountered during loading
    /// </summary>
    public List<string> Warnings { get; set; } = new();

    /// <summary>
    /// Time taken to load the data
    /// </summary>
    public TimeSpan LoadDuration { get; set; }

    /// <summary>
    /// File size in bytes
    /// </summary>
    public long FileSizeBytes { get; set; }
}

/// <summary>
/// Parameters for loading data
/// </summary>
public class DataLoadParameters
{
    /// <summary>
    /// Path to the CSV file
    /// </summary>
    public string FilePath { get; set; } = string.Empty;

    /// <summary>
    /// Countries to filter (null = all countries)
    /// </summary>
    public List<string>? Countries { get; set; }

    /// <summary>
    /// Start year for filtering (null = no filter)
    /// </summary>
    public int? StartYear { get; set; }

    /// <summary>
    /// End year for filtering (null = no filter)
    /// </summary>
    public int? EndYear { get; set; }

    /// <summary>
    /// Specific variables/columns to load (null = all columns)
    /// </summary>
    public List<string>? Variables { get; set; }

    /// <summary>
    /// Name of the country column in the CSV
    /// </summary>
    public string CountryColumnName { get; set; } = "Country";

    /// <summary>
    /// Name of the year column in the CSV
    /// </summary>
    public string YearColumnName { get; set; } = "Year";

    /// <summary>
    /// CSV delimiter (default: comma)
    /// </summary>
    public string Delimiter { get; set; } = ",";

    /// <summary>
    /// Whether the CSV has a header row
    /// </summary>
    public bool HasHeaderRow { get; set; } = true;

    /// <summary>
    /// Encoding to try (null = auto-detect)
    /// </summary>
    public string? Encoding { get; set; }

    /// <summary>
    /// Skip rows with errors instead of failing
    /// </summary>
    public bool SkipErrorRows { get; set; } = true;

    /// <summary>
    /// Maximum number of rows to load (null = unlimited)
    /// </summary>
    public int? MaxRows { get; set; }
}
