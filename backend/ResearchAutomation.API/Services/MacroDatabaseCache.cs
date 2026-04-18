using System.Collections.Concurrent;
using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;

namespace ResearchAutomation.API.Services;

/// <summary>
/// Singleton service that caches MACRODATABASE in memory for fast access
/// CRITICAL: Loads 740MB CSV once at startup, reuses for all requests
/// </summary>
public class MacroDatabaseCache
{
    private readonly ILogger<MacroDatabaseCache> _logger;
    private readonly string _databasePath;
    private ConcurrentDictionary<string, List<MacroDataRow>> _dataByCountry;
    private bool _isLoaded = false;
    private readonly object _loadLock = new();

    public MacroDatabaseCache(ILogger<MacroDatabaseCache> logger, IConfiguration configuration)
    {
        _logger = logger;
        _databasePath = configuration["DatabasePath"]
            ?? Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "data", "processed", "MACRODATABASE_V10", "MACRODATABASE_V10_with_SRO.csv");

        _dataByCountry = new ConcurrentDictionary<string, List<MacroDataRow>>();
    }

    /// <summary>
    /// Loads the entire database into memory (called once at startup)
    /// </summary>
    public async Task LoadAsync()
    {
        if (_isLoaded) return;

        lock (_loadLock)
        {
            if (_isLoaded) return;

            _logger.LogInformation("🔄 Loading MACRODATABASE into memory cache...");
            _logger.LogInformation("   Path: {Path}", _databasePath);

            var sw = System.Diagnostics.Stopwatch.StartNew();

            if (!File.Exists(_databasePath))
            {
                _logger.LogError("❌ Database file not found at: {Path}", _databasePath);
                throw new FileNotFoundException($"Database file not found: {_databasePath}");
            }

            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                MissingFieldFound = null,
                BadDataFound = null
            };

            using (var reader = new StreamReader(_databasePath))
            using (var csv = new CsvReader(reader, config))
            {
                csv.Read();
                csv.ReadHeader();
                var headers = csv.HeaderRecord;

                int rowCount = 0;
                while (csv.Read())
                {
                    var iso3 = csv.GetField("iso3");
                    var yearStr = csv.GetField("year");

                    // Skip rows with invalid iso3 or year
                    if (string.IsNullOrEmpty(iso3) || string.IsNullOrEmpty(yearStr))
                        continue;

                    // Parse year - skip if not a valid integer
                    if (!int.TryParse(yearStr, out int year))
                        continue;

                    var row = new MacroDataRow
                    {
                        ISO3 = iso3.ToUpper(),
                        Year = year,
                        Data = new Dictionary<string, string>()
                    };

                    // Store all columns
                    foreach (var header in headers)
                    {
                        try
                        {
                            var value = csv.GetField(header);
                            if (!string.IsNullOrEmpty(value))
                            {
                                row.Data[header] = value;
                            }
                        }
                        catch { }
                    }

                    if (!_dataByCountry.ContainsKey(iso3.ToUpper()))
                    {
                        _dataByCountry[iso3.ToUpper()] = new List<MacroDataRow>();
                    }

                    _dataByCountry[iso3.ToUpper()].Add(row);
                    rowCount++;

                    if (rowCount % 10000 == 0)
                    {
                        _logger.LogInformation("   Loaded {Count} rows...", rowCount);
                    }
                }

                sw.Stop();
                _logger.LogInformation("✅ MACRODATABASE loaded successfully!");
                _logger.LogInformation("   Total rows: {RowCount}", rowCount);
                _logger.LogInformation("   Countries: {CountryCount}", _dataByCountry.Count);
                _logger.LogInformation("   Load time: {Time}ms", sw.ElapsedMilliseconds);
                _logger.LogInformation("   Memory usage: ~{Memory}MB", GC.GetTotalMemory(false) / 1024 / 1024);

                _isLoaded = true;
            }
        }
    }

    /// <summary>
    /// Gets data for specific countries and variable
    /// </summary>
    public List<MacroDataRow> GetData(List<string> countries, int? startYear = null, int? endYear = null)
    {
        if (!_isLoaded)
        {
            throw new InvalidOperationException("Database cache not loaded. Call LoadAsync() first.");
        }

        var result = new List<MacroDataRow>();

        foreach (var country in countries)
        {
            var countryUpper = country.ToUpper();
            if (_dataByCountry.TryGetValue(countryUpper, out var countryData))
            {
                var filteredData = countryData.AsEnumerable();

                if (startYear.HasValue)
                    filteredData = filteredData.Where(r => r.Year >= startYear.Value);

                if (endYear.HasValue)
                    filteredData = filteredData.Where(r => r.Year <= endYear.Value);

                result.AddRange(filteredData);
            }
        }

        return result;
    }

    /// <summary>
    /// Gets data for all countries
    /// </summary>
    public List<MacroDataRow> GetAllData(int? startYear = null, int? endYear = null)
    {
        if (!_isLoaded)
        {
            throw new InvalidOperationException("Database cache not loaded. Call LoadAsync() first.");
        }

        var result = new List<MacroDataRow>();

        foreach (var countryData in _dataByCountry.Values)
        {
            var filteredData = countryData.AsEnumerable();

            if (startYear.HasValue)
                filteredData = filteredData.Where(r => r.Year >= startYear.Value);

            if (endYear.HasValue)
                filteredData = filteredData.Where(r => r.Year <= endYear.Value);

            result.AddRange(filteredData);
        }

        return result;
    }

    /// <summary>
    /// Gets available countries
    /// </summary>
    public List<string> GetAvailableCountries()
    {
        return _dataByCountry.Keys.ToList();
    }

    public bool IsLoaded => _isLoaded;
}

/// <summary>
/// Represents a single row from MACRODATABASE
/// </summary>
public class MacroDataRow
{
    public string ISO3 { get; set; }
    public int Year { get; set; }
    public Dictionary<string, string> Data { get; set; }

    /// <summary>
    /// Gets a numeric value from the row (handles NA, empty, etc.)
    /// </summary>
    public double? GetNumeric(string column)
    {
        if (Data.TryGetValue(column, out var value))
        {
            if (string.IsNullOrEmpty(value) || value == "NA" || value == "NaN")
                return null;

            if (double.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
                return result;
        }
        return null;
    }

    /// <summary>
    /// Gets a string value from the row
    /// </summary>
    public string GetString(string column)
    {
        if (Data.TryGetValue(column, out var value))
            return value;
        return null;
    }
}
