namespace ResearchAutomation.Agents.Models.Data;

/// <summary>
/// Result of data validation with detailed quality metrics
/// </summary>
public class ValidationResult
{
    /// <summary>
    /// Whether the data passed all critical validations
    /// </summary>
    public bool IsValid { get; set; }

    /// <summary>
    /// Overall data quality score (0-100)
    /// </summary>
    public double QualityScore { get; set; }

    /// <summary>
    /// Critical errors that prevent analysis
    /// </summary>
    public List<ValidationError> Errors { get; set; } = new();

    /// <summary>
    /// Non-critical warnings and recommendations
    /// </summary>
    public List<ValidationWarning> Warnings { get; set; } = new();

    /// <summary>
    /// Data quality metrics
    /// </summary>
    public DataQualityMetrics Metrics { get; set; } = new();

    /// <summary>
    /// Column-specific validation results
    /// </summary>
    public Dictionary<string, ColumnValidation> ColumnValidations { get; set; } = new();

    /// <summary>
    /// Recommendations for data cleaning or improvement
    /// </summary>
    public List<string> Recommendations { get; set; } = new();

    /// <summary>
    /// Time taken for validation
    /// </summary>
    public TimeSpan ValidationDuration { get; set; }
}

/// <summary>
/// Critical error in data validation
/// </summary>
public class ValidationError
{
    public string Code { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? ColumnName { get; set; }
    public ValidationSeverity Severity { get; set; } = ValidationSeverity.Error;
}

/// <summary>
/// Non-critical warning in data validation
/// </summary>
public class ValidationWarning
{
    public string Code { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? ColumnName { get; set; }
    public ValidationSeverity Severity { get; set; } = ValidationSeverity.Warning;
}

/// <summary>
/// Overall data quality metrics
/// </summary>
public class DataQualityMetrics
{
    /// <summary>
    /// Total number of rows
    /// </summary>
    public int TotalRows { get; set; }

    /// <summary>
    /// Total number of columns
    /// </summary>
    public int TotalColumns { get; set; }

    /// <summary>
    /// Percentage of missing values across all cells
    /// </summary>
    public double MissingValuePercentage { get; set; }

    /// <summary>
    /// Number of complete rows (no missing values)
    /// </summary>
    public int CompleteRows { get; set; }

    /// <summary>
    /// Percentage of complete rows
    /// </summary>
    public double CompleteRowsPercentage { get; set; }

    /// <summary>
    /// Number of duplicate rows detected
    /// </summary>
    public int DuplicateRows { get; set; }

    /// <summary>
    /// Columns with high missing value percentage (&gt;50%)
    /// </summary>
    public List<string> ColumnsWithHighMissing { get; set; } = new();

    /// <summary>
    /// Memory size estimate in bytes
    /// </summary>
    public long MemorySizeBytes { get; set; }
}

/// <summary>
/// Validation result for a specific column
/// </summary>
public class ColumnValidation
{
    public string ColumnName { get; set; } = string.Empty;
    public DataType DataType { get; set; }
    public bool IsValid { get; set; }
    public int TotalValues { get; set; }
    public int MissingValues { get; set; }
    public double MissingPercentage { get; set; }
    public int UniqueValues { get; set; }
    public object? MinValue { get; set; }
    public object? MaxValue { get; set; }
    public List<string> Issues { get; set; } = new();

    /// <summary>
    /// For numeric columns: outliers detected
    /// </summary>
    public int OutliersDetected { get; set; }

    /// <summary>
    /// For numeric columns: mean value
    /// </summary>
    public double? Mean { get; set; }

    /// <summary>
    /// For numeric columns: standard deviation
    /// </summary>
    public double? StdDev { get; set; }
}

/// <summary>
/// Severity level for validation issues
/// </summary>
public enum ValidationSeverity
{
    Info,
    Warning,
    Error,
    Critical
}

/// <summary>
/// Parameters for data validation
/// </summary>
public class ValidationParameters
{
    /// <summary>
    /// Required columns that must be present
    /// </summary>
    public List<string> RequiredColumns { get; set; } = new();

    /// <summary>
    /// Maximum allowed percentage of missing values per column
    /// </summary>
    public double MaxMissingPercentage { get; set; } = 50.0;

    /// <summary>
    /// Whether to check for outliers in numeric columns
    /// </summary>
    public bool CheckOutliers { get; set; } = true;

    /// <summary>
    /// Outlier detection method (IQR multiplier, default 1.5)
    /// </summary>
    public double OutlierThreshold { get; set; } = 1.5;

    /// <summary>
    /// Whether to check for duplicate rows
    /// </summary>
    public bool CheckDuplicates { get; set; } = true;

    /// <summary>
    /// Expected year range (for validation)
    /// </summary>
    public (int? Min, int? Max)? ExpectedYearRange { get; set; }

    /// <summary>
    /// Whether to check for year continuity (no gaps)
    /// </summary>
    public bool CheckYearContinuity { get; set; } = false;

    /// <summary>
    /// Name of the year column
    /// </summary>
    public string YearColumnName { get; set; } = "Year";

    /// <summary>
    /// Name of the country column
    /// </summary>
    public string CountryColumnName { get; set; } = "Country";
}
