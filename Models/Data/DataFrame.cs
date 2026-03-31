namespace ResearchAutomation.Agents.Models.Data;

/// <summary>
/// Represents a tabular dataset similar to pandas DataFrame
/// Optimized for econometric data with countries, years, and variables
/// </summary>
public class DataFrame
{
    /// <summary>
    /// Column definitions and metadata
    /// </summary>
    public List<DataColumn> Columns { get; set; } = new();

    /// <summary>
    /// Actual data rows
    /// Each row is a dictionary: columnName -> value
    /// </summary>
    public List<Dictionary<string, object?>> Rows { get; set; } = new();

    /// <summary>
    /// Metadata about the dataframe
    /// </summary>
    public DataFrameMetadata Metadata { get; set; } = new();

    /// <summary>
    /// Number of rows in the dataframe
    /// </summary>
    public int RowCount => Rows.Count;

    /// <summary>
    /// Number of columns in the dataframe
    /// </summary>
    public int ColumnCount => Columns.Count;

    /// <summary>
    /// Get all unique values from a column
    /// </summary>
    public List<object> GetUniqueValues(string columnName)
    {
        return Rows
            .Select(row => row.ContainsKey(columnName) ? row[columnName] : null)
            .Where(val => val != null)
            .Distinct()
            .ToList()!;
    }

    /// <summary>
    /// Get all values from a column as a typed list
    /// </summary>
    public List<T> GetColumnValues<T>(string columnName)
    {
        return Rows
            .Select(row => row.ContainsKey(columnName) ? row[columnName] : default(T))
            .Where(val => val != null)
            .Cast<T>()
            .ToList();
    }

    /// <summary>
    /// Filter dataframe by condition
    /// </summary>
    public DataFrame Filter(Func<Dictionary<string, object?>, bool> predicate)
    {
        return new DataFrame
        {
            Columns = new List<DataColumn>(Columns),
            Rows = Rows.Where(predicate).ToList(),
            Metadata = Metadata
        };
    }

    /// <summary>
    /// Select specific columns
    /// </summary>
    public DataFrame SelectColumns(List<string> columnNames)
    {
        return new DataFrame
        {
            Columns = Columns.Where(c => columnNames.Contains(c.Name)).ToList(),
            Rows = Rows.Select(row =>
                columnNames.ToDictionary(
                    name => name,
                    name => row.ContainsKey(name) ? row[name] : null
                )
            ).ToList(),
            Metadata = Metadata
        };
    }

    /// <summary>
    /// Get summary statistics for numeric columns
    /// </summary>
    public Dictionary<string, ColumnStatistics> GetSummaryStatistics()
    {
        var result = new Dictionary<string, ColumnStatistics>();

        foreach (var column in Columns.Where(c => c.DataType == DataType.Numeric || c.DataType == DataType.Integer))
        {
            var values = GetColumnValues<double>(column.Name);
            if (values.Any())
            {
                result[column.Name] = new ColumnStatistics
                {
                    Count = values.Count,
                    Mean = values.Average(),
                    Min = values.Min(),
                    Max = values.Max(),
                    StdDev = CalculateStdDev(values)
                };
            }
        }

        return result;
    }

    private double CalculateStdDev(List<double> values)
    {
        if (values.Count < 2) return 0;

        var mean = values.Average();
        var sumSquaredDiff = values.Sum(v => Math.Pow(v - mean, 2));
        return Math.Sqrt(sumSquaredDiff / (values.Count - 1));
    }
}

/// <summary>
/// Column definition with metadata
/// </summary>
public class DataColumn
{
    public string Name { get; set; } = string.Empty;
    public DataType DataType { get; set; }
    public string? Description { get; set; }
    public bool IsRequired { get; set; }
    public int NullCount { get; set; }
    public object? DefaultValue { get; set; }
}

/// <summary>
/// Data types supported
/// </summary>
public enum DataType
{
    String,
    Integer,
    Numeric,      // Double/Float
    Boolean,
    DateTime,
    Unknown
}

/// <summary>
/// Metadata about the dataframe
/// </summary>
public class DataFrameMetadata
{
    public string SourceFile { get; set; } = string.Empty;
    public DateTime LoadedAt { get; set; } = DateTime.UtcNow;
    public string Encoding { get; set; } = "UTF-8";
    public int TotalRowsInSource { get; set; }
    public int FilteredRows { get; set; }
    public List<string>? AppliedFilters { get; set; }
    public Dictionary<string, object> CustomMetadata { get; set; } = new();
}

/// <summary>
/// Summary statistics for a column
/// </summary>
public class ColumnStatistics
{
    public int Count { get; set; }
    public double Mean { get; set; }
    public double Min { get; set; }
    public double Max { get; set; }
    public double StdDev { get; set; }
    public double Median { get; set; }
    public double Q1 { get; set; }
    public double Q3 { get; set; }
}
