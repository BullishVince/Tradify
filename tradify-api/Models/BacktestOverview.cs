namespace tradify_api.Models;

public record BacktestOverview(
    IReadOnlyList<MetricDto> QuickMetrics,
    IReadOnlyList<RuleDto> Rules,
    IReadOnlyList<IndicatorDto> Indicators,
    IReadOnlyList<string> EntryRules,
    IReadOnlyList<string> ExitRules,
    IReadOnlyList<StatDto> Stats,
    IReadOnlyList<int> EquityCurve,
    IReadOnlyList<RunDto> RecentRuns,
    string StrategyPreview
);
