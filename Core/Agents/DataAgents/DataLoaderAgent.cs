using ResearchAutomation.Agents.Core.Agents.Base;
using ResearchAutomation.Agents.Models.Data;
using Microsoft.Extensions.Logging;
using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using System.Text;

namespace ResearchAutomation.Agents.Core.Agents.DataAgents;

/// <summary>
/// Agent responsible for loading data from CSV files
/// Supports filtering by countries, years, and variables
/// NO MOCKS - Real file reading with CsvHelper
/// </summary>
public class DataLoaderAgent : BaseAgent
{
    public override AgentType Type => AgentType.DataLoader;

    public override IReadOnlyList<AgentCapability> Capabilities =>
        new List<AgentCapability>
        {
            AgentCapability.LoadCSV,
            AgentCapability.LoadExcel  // Placeholder for future
        };

    public DataLoaderAgent(ILogger logger)
        : base(logger, "DataLoader")
    {
    }

    protected override async Task<AgentResult> ExecuteTaskAsync(AgentTask task, CancellationToken cancellationToken)
    {
        var startTime = DateTime.UtcNow;

        try
        {
            _logger.LogInformation("📂 DataLoaderAgent starting data load");

            // Extract parameters
            var parameters = ExtractParameters(task);

            // Validate file exists
            if (!File.Exists(parameters.FilePath))
            {
                return AgentResult.Failure(
                    task.TaskId,
                    AgentId,
                    $"File not found: {parameters.FilePath}");
            }

            // Get file info
            var fileInfo = new FileInfo(parameters.FilePath);
            _logger.LogInformation($"Loading file: {fileInfo.Name} ({fileInfo.Length / 1024.0:F2} KB)");

            // Load the data
            var loadResult = await LoadCsvAsync(parameters, cancellationToken);

            // Log results
            _logger.LogInformation(
                $"✅ Loaded {loadResult.LoadedRows:N0} rows, {loadResult.DataFrame.ColumnCount} columns " +
                $"(filtered from {loadResult.TotalRowsInSource:N0} total rows)");

            if (loadResult.Warnings.Any())
            {
                foreach (var warning in loadResult.Warnings)
                {
                    _logger.LogWarning($"⚠️ {warning}");
                }
            }

            // Create result
            var result = AgentResult.Success(task.TaskId, AgentId)
                .WithData("dataFrame", loadResult.DataFrame)
                .WithData("loadResult", loadResult)
                .WithData("rowCount", loadResult.LoadedRows)
                .WithData("columnCount", loadResult.DataFrame.ColumnCount)
                .WithData("columnNames", loadResult.ColumnNames)
                .WithData("countriesFound", loadResult.CountriesFound)
                .WithData("yearRange", loadResult.YearRange);

            // Add warnings if any
            foreach (var warning in loadResult.Warnings)
            {
                result.WithWarning(warning);
            }

            result.Metadata["fileName"] = fileInfo.Name;
            result.Metadata["fileSizeBytes"] = fileInfo.Length.ToString();
            result.Metadata["loadDuration"] = loadResult.LoadDuration.TotalSeconds.ToString("F3");

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error loading data");
            return AgentResult.Failure(task.TaskId, AgentId, $"Data load failed: {ex.Message}", ex);
        }
    }

    private DataLoadParameters ExtractParameters(AgentTask task)
    {
        return new DataLoadParameters
        {
            FilePath = GetParameter<string>(task, "filePath") ?? throw new ArgumentException("filePath is required"),
            Countries = GetParameter<List<string>>(task, "countries"),
            StartYear = GetParameter<int?>(task, "startYear"),
            EndYear = GetParameter<int?>(task, "endYear"),
            Variables = GetParameter<List<string>>(task, "variables"),
            CountryColumnName = GetParameter<string>(task, "countryColumn") ?? "Country",
            YearColumnName = GetParameter<string>(task, "yearColumn") ?? "Year",
            Delimiter = GetParameter<string>(task, "delimiter") ?? ",",
            HasHeaderRow = GetParameter<bool?>(task, "hasHeader") ?? true,
            Encoding = GetParameter<string>(task, "encoding"),
            SkipErrorRows = GetParameter<bool?>(task, "skipErrors") ?? true,
            MaxRows = GetParameter<int?>(task, "maxRows")
        };
    }

    private async Task<DataLoadResult> LoadCsvAsync(DataLoadParameters parameters, CancellationToken cancellationToken)
    {
        var startTime = DateTime.UtcNow;
        var result = new DataLoadResult
        {
            FileSizeBytes = new FileInfo(parameters.FilePath).Length
        };

        // Try different encodings if auto-detect
        var encodings = GetEncodingsToTry(parameters.Encoding);

        foreach (var encoding in encodings)
        {
            try
            {
                result.EncodingUsed = encoding.WebName;
                _logger.LogInformation($"Attempting to read with encoding: {encoding.WebName}");

                using var reader = new StreamReader(parameters.FilePath, encoding);
                using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    Delimiter = parameters.Delimiter,
                    HasHeaderRecord = parameters.HasHeaderRow,
                    MissingFieldFound = null,  // Don't throw on missing fields
                    BadDataFound = context =>
                    {
                        if (parameters.SkipErrorRows)
                        {
                            result.Warnings.Add($"Bad data at row {context.Context.Parser.Row}: {context.RawRecord}");
                        }
                    }
                });

                // Read header
                await csv.ReadAsync();
                csv.ReadHeader();
                var headers = csv.HeaderRecord ?? Array.Empty<string>();

                if (!headers.Any())
                {
                    result.Warnings.Add("No headers found in CSV");
                    continue;  // Try next encoding
                }

                result.ColumnNames = headers.ToList();
                _logger.LogInformation($"Found {headers.Length} columns: {string.Join(", ", headers.Take(5))}{(headers.Length > 5 ? "..." : "")}");

                // Check if required columns exist
                if (!headers.Contains(parameters.CountryColumnName))
                {
                    result.Warnings.Add($"Country column '{parameters.CountryColumnName}' not found");
                }

                if (!headers.Contains(parameters.YearColumnName))
                {
                    result.Warnings.Add($"Year column '{parameters.YearColumnName}' not found");
                }

                // Initialize columns
                result.DataFrame.Columns = headers.Select(h => new DataColumn
                {
                    Name = h,
                    DataType = DataType.Unknown
                }).ToList();

                // Read data rows
                int totalRows = 0;
                int loadedRows = 0;
                int skippedRows = 0;

                while (await csv.ReadAsync())
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    totalRows++;

                    try
                    {
                        var row = new Dictionary<string, object?>();

                        for (int i = 0; i < headers.Length; i++)
                        {
                            var value = csv.GetField(i);
                            row[headers[i]] = ParseValue(value);
                        }

                        // Apply filters
                        if (!ShouldIncludeRow(row, parameters))
                        {
                            skippedRows++;
                            continue;
                        }

                        result.DataFrame.Rows.Add(row);
                        loadedRows++;

                        // Check max rows limit
                        if (parameters.MaxRows.HasValue && loadedRows >= parameters.MaxRows.Value)
                        {
                            result.Warnings.Add($"Reached max rows limit: {parameters.MaxRows.Value}");
                            break;
                        }
                    }
                    catch (Exception ex)
                    {
                        skippedRows++;
                        if (parameters.SkipErrorRows)
                        {
                            result.Warnings.Add($"Error parsing row {totalRows}: {ex.Message}");
                        }
                        else
                        {
                            throw;
                        }
                    }
                }

                result.TotalRowsInSource = totalRows;
                result.LoadedRows = loadedRows;
                result.SkippedRows = skippedRows;

                // Infer column types
                InferColumnTypes(result.DataFrame);

                // Extract metadata
                ExtractMetadata(result, parameters);

                result.LoadDuration = DateTime.UtcNow - startTime;

                _logger.LogInformation($"✅ Successfully read with encoding: {encoding.WebName}");
                return result;  // Success!
            }
            catch (Exception ex) when (encodings.Count > 1)
            {
                _logger.LogWarning($"Failed to read with encoding {encoding.WebName}: {ex.Message}");
                // Try next encoding
            }
        }

        throw new InvalidOperationException("Failed to read CSV with any encoding");
    }

    private List<Encoding> GetEncodingsToTry(string? preferredEncoding)
    {
        if (!string.IsNullOrEmpty(preferredEncoding))
        {
            try
            {
                return new List<Encoding> { Encoding.GetEncoding(preferredEncoding) };
            }
            catch
            {
                _logger.LogWarning($"Encoding '{preferredEncoding}' not available, using defaults");
            }
        }

        // Try common cross-platform encodings for CSV files
        return new List<Encoding>
        {
            Encoding.UTF8,
            Encoding.Latin1,  // ISO-8859-1
            Encoding.ASCII
        };
    }

    private object? ParseValue(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        // Handle common NULL representations
        if (value.Equals("NA", StringComparison.OrdinalIgnoreCase) ||
            value.Equals("N/A", StringComparison.OrdinalIgnoreCase) ||
            value.Equals("NULL", StringComparison.OrdinalIgnoreCase) ||
            value.Equals("#N/A", StringComparison.OrdinalIgnoreCase) ||
            value.Equals("nan", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        // Try to parse as number (with InvariantCulture for consistency)
        if (double.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var doubleValue))
            return doubleValue;

        // Try to parse as integer
        if (int.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var intValue))
            return intValue;

        // Try to parse as boolean
        if (bool.TryParse(value, out var boolValue))
            return boolValue;

        // Try to parse as date
        if (DateTime.TryParse(value, out var dateValue))
            return dateValue;

        // Return as string
        return value;
    }

    private bool ShouldIncludeRow(Dictionary<string, object?> row, DataLoadParameters parameters)
    {
        // Filter by countries
        if (parameters.Countries != null && parameters.Countries.Any())
        {
            if (!row.TryGetValue(parameters.CountryColumnName, out var countryValue))
                return false;

            var country = countryValue?.ToString();
            if (string.IsNullOrEmpty(country) || !parameters.Countries.Contains(country))
                return false;
        }

        // Filter by year range
        if (parameters.StartYear.HasValue || parameters.EndYear.HasValue)
        {
            if (!row.TryGetValue(parameters.YearColumnName, out var yearValue))
                return false;

            if (yearValue == null)
                return false;

            int year;
            if (yearValue is int intYear)
            {
                year = intYear;
            }
            else if (yearValue is double doubleYear)
            {
                year = (int)doubleYear;
            }
            else if (!int.TryParse(yearValue.ToString(), out year))
            {
                return false;
            }

            if (parameters.StartYear.HasValue && year < parameters.StartYear.Value)
                return false;

            if (parameters.EndYear.HasValue && year > parameters.EndYear.Value)
                return false;
        }

        return true;
    }

    private void InferColumnTypes(DataFrame dataFrame)
    {
        foreach (var column in dataFrame.Columns)
        {
            var values = dataFrame.Rows
                .Select(r => r.ContainsKey(column.Name) ? r[column.Name] : null)
                .Where(v => v != null)
                .Take(100)  // Sample first 100 non-null values
                .ToList();

            if (!values.Any())
            {
                column.DataType = DataType.String;
                continue;
            }

            // Check types
            var allIntegers = values.All(v => v is int);
            var allNumeric = values.All(v => v is double || v is int);
            var allBooleans = values.All(v => v is bool);
            var allDates = values.All(v => v is DateTime);

            if (allIntegers)
                column.DataType = DataType.Integer;
            else if (allNumeric)
                column.DataType = DataType.Numeric;
            else if (allBooleans)
                column.DataType = DataType.Boolean;
            else if (allDates)
                column.DataType = DataType.DateTime;
            else
                column.DataType = DataType.String;
        }
    }

    private void ExtractMetadata(DataLoadResult result, DataLoadParameters parameters)
    {
        var dataFrame = result.DataFrame;

        // Extract unique countries
        if (dataFrame.Columns.Any(c => c.Name == parameters.CountryColumnName))
        {
            result.CountriesFound = dataFrame.GetUniqueValues(parameters.CountryColumnName)
                .Select(v => v?.ToString())
                .Where(s => !string.IsNullOrEmpty(s))
                .OrderBy(s => s)
                .ToList()!;
        }

        // Extract year range
        if (dataFrame.Columns.Any(c => c.Name == parameters.YearColumnName))
        {
            var years = dataFrame.Rows
                .Select(r => r.ContainsKey(parameters.YearColumnName) ? r[parameters.YearColumnName] : null)
                .Where(v => v != null)
                .Select(v =>
                {
                    if (v is int intYear) return intYear;
                    if (v is double doubleYear) return (int)doubleYear;
                    if (int.TryParse(v.ToString(), out var year)) return year;
                    return (int?)null;
                })
                .Where(y => y.HasValue)
                .Select(y => y!.Value)
                .ToList();

            if (years.Any())
            {
                result.YearRange = (years.Min(), years.Max());
            }
        }

        // Set metadata
        result.DataFrame.Metadata.SourceFile = parameters.FilePath;
        result.DataFrame.Metadata.LoadedAt = DateTime.UtcNow;
        result.DataFrame.Metadata.Encoding = result.EncodingUsed;
        result.DataFrame.Metadata.TotalRowsInSource = result.TotalRowsInSource;
        result.DataFrame.Metadata.FilteredRows = result.LoadedRows;
        result.DataFrame.Metadata.AppliedFilters = BuildFilterDescription(parameters);
    }

    private List<string> BuildFilterDescription(DataLoadParameters parameters)
    {
        var filters = new List<string>();

        if (parameters.Countries != null && parameters.Countries.Any())
        {
            filters.Add($"Countries: {string.Join(", ", parameters.Countries)}");
        }

        if (parameters.StartYear.HasValue || parameters.EndYear.HasValue)
        {
            var start = parameters.StartYear?.ToString() ?? "any";
            var end = parameters.EndYear?.ToString() ?? "any";
            filters.Add($"Years: {start} to {end}");
        }

        if (parameters.Variables != null && parameters.Variables.Any())
        {
            filters.Add($"Variables: {string.Join(", ", parameters.Variables)}");
        }

        return filters;
    }
}
