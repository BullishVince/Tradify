using System.Globalization;
using tradify_api.Models;

namespace tradify_api.Services;

public class BacktestRunner
{
    private readonly MockBacktestData _mockData;
    private readonly string _historicalDataPath;
    private readonly string _strategiesPath;

    public BacktestRunner(MockBacktestData mockData, IConfiguration configuration, IWebHostEnvironment env)
    {
        _mockData = mockData;
        var configuredPath = configuration["Backtest:HistoricalDataPath"];
        _historicalDataPath = ResolvePath(configuredPath, env.ContentRootPath);
        var strategiesPath = configuration["Backtest:StrategiesPath"];
        _strategiesPath = ResolvePath(strategiesPath, env.ContentRootPath);
    }

    public BacktestOverview GetOverview()
    {
        return BuildOverview();
    }

    public IReadOnlyList<string> GetStrategyIds()
    {
        if (!Directory.Exists(_strategiesPath))
        {
            return Array.Empty<string>();
        }

        return Directory.EnumerateFiles(_strategiesPath, "*.strat")
            .Select(path => Path.GetFileNameWithoutExtension(path))
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .OrderBy(name => name)
            .ToList();
    }

    public BacktestOverview Run(BacktestRequest request)
    {
        var startDate = request.StartDate.Date;
        var endDate = request.EndDate.Date;

        if (endDate < startDate)
        {
            (startDate, endDate) = (endDate, startDate);
        }

        var strategyPreview = LoadStrategyPreview(request.StrategyId);
        return BuildOverview(startDate, endDate, strategyPreview);
    }

    private BacktestOverview BuildOverview(
        DateTime? startDate = null,
        DateTime? endDate = null,
        string? strategyPreview = null)
    {
        var overview = _mockData.GetOverview();
        var summary = LoadSummary(startDate, endDate);

        if (!string.IsNullOrWhiteSpace(strategyPreview))
        {
            overview = overview with { StrategyPreview = strategyPreview };
        }

        if (summary is null)
        {
            return overview;
        }

        var range = $"{summary.Start:yyyy-MM-dd} to {summary.End:yyyy-MM-dd}";
        var quickMetrics = overview.QuickMetrics
            .Select(metric => metric.Label switch
            {
                "Data range" => metric with { Value = range },
                "Bars" => metric with { Value = summary.Bars.ToString("N0", CultureInfo.InvariantCulture) },
                _ => metric
            })
            .ToList();

        return overview with { QuickMetrics = quickMetrics };
    }

    private CsvSummary? LoadSummary(DateTime? startDate, DateTime? endDate)
    {
        var files = GetCandidateFiles(startDate, endDate).ToList();
        if (files.Count == 0)
        {
            return null;
        }

        DateTime? start = null;
        DateTime? end = null;
        var bars = 0;
        var rangeStart = startDate?.Date;
        var rangeEndExclusive = endDate?.Date.AddDays(1);

        foreach (var file in files)
        {
            foreach (var line in File.ReadLines(file))
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                var timestamp = TryParseTimestamp(line);
                if (timestamp is null)
                {
                    continue;
                }

                if (rangeStart.HasValue && timestamp.Value < rangeStart.Value)
                {
                    continue;
                }

                if (rangeEndExclusive.HasValue && timestamp.Value >= rangeEndExclusive.Value)
                {
                    continue;
                }

                bars++;
                start ??= timestamp;
                end = timestamp;
            }
        }

        if (start is null || end is null)
        {
            return null;
        }

        return new CsvSummary(start.Value, end.Value, bars);
    }

    private static DateTime? TryParseTimestamp(string line)
    {
        var parts = line.Split(',');
        if (parts.Length < 2)
        {
            return null;
        }

        var timestampText = $"{parts[0]} {parts[1]}";
        return DateTime.TryParseExact(
                timestampText,
                "yyyy.MM.dd HH:mm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var timestamp)
            ? timestamp
            : null;
    }

    private string? LoadStrategyPreview(string strategyId)
    {
        if (string.IsNullOrWhiteSpace(strategyId))
        {
            return null;
        }

        var safeName = Path.GetFileName(strategyId);
        if (string.IsNullOrWhiteSpace(safeName))
        {
            return null;
        }

        var fileName = safeName.EndsWith(".strat", StringComparison.OrdinalIgnoreCase)
            ? safeName
            : $"{safeName}.strat";

        var fullPath = Path.Combine(_strategiesPath, fileName);
        if (!File.Exists(fullPath))
        {
            return null;
        }

        return File.ReadAllText(fullPath);
    }

    private IEnumerable<string> GetCandidateFiles(DateTime? startDate, DateTime? endDate)
    {
        if (!Directory.Exists(_historicalDataPath))
        {
            return Array.Empty<string>();
        }

        var files = Directory.EnumerateFiles(_historicalDataPath, "DAT_MT_GBPUSD_M1_*.csv")
            .Select(path => new { Path = path, Year = TryGetYear(path) })
            .Where(item => item.Year.HasValue)
            .ToList();

        if (startDate.HasValue && endDate.HasValue)
        {
            var startYear = startDate.Value.Year;
            var endYear = endDate.Value.Year;
            files = files
                .Where(item => item.Year >= startYear && item.Year <= endYear)
                .ToList();
        }

        return files
            .OrderBy(item => item.Year)
            .Select(item => item.Path);
    }

    private static int? TryGetYear(string path)
    {
        var fileName = Path.GetFileNameWithoutExtension(path);
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return null;
        }

        var parts = fileName.Split('_');
        var yearText = parts.LastOrDefault();
        return int.TryParse(yearText, out var year) ? year : null;
    }

    private static string ResolvePath(string? configuredPath, string contentRootPath)
    {
        if (string.IsNullOrWhiteSpace(configuredPath))
        {
            return Path.GetFullPath(Path.Combine(contentRootPath, "..", "historical_data"));
        }

        if (Path.IsPathRooted(configuredPath))
        {
            return Path.GetFullPath(configuredPath);
        }

        return Path.GetFullPath(Path.Combine(contentRootPath, configuredPath));
    }
}
