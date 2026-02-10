using tradify_api.Models;

namespace tradify_api.Services;

public class MockBacktestData
{
    public BacktestOverview GetOverview()
    {
        return new BacktestOverview(
            QuickMetrics: new List<MetricDto>
            {
                new("Data range", "2022-01-01 to 2022-12-31"),
                new("Pair", "GBPUSD - M1"),
                new("Bars", "515,000"),
                new("Slippage", "0.2 pips")
            },
            Rules: new List<RuleDto>
            {
                new("Daily drawdown", "5%"),
                new("Max drawdown", "10%"),
                new("Profit target", "10%"),
                new("Trading days", "10 min")
            },
            Indicators: new List<IndicatorDto>
            {
                new("SMA", "20, 50, 200", true),
                new("EMA", "21, 55", true),
                new("RSI", "14, 30-70 bands", true),
                new("MACD", "12-26-9", false),
                new("Bollinger Bands", "20, 2 dev", true)
            },
            EntryRules: new List<string>
            {
                "Trend filter: EMA 55 above EMA 200",
                "Momentum: RSI above 55",
                "Price action: closes above SMA 20",
                "Spread check: < 1.5 pips"
            },
            ExitRules: new List<string>
            {
                "Take profit: 1:2 risk-reward",
                "Stop loss: swing low/high",
                "Time stop: 6 hours",
                "Trailing stop: 1 ATR"
            },
            Stats: new List<StatDto>
            {
                new("Net profit", "+18.6%", "$9,320"),
                new("Max drawdown", "-4.2%", "$2,110"),
                new("Win rate", "54%", "182 / 338"),
                new("Profit factor", "1.62", "avg win 1.9R"),
                new("Avg win", "$142", "0.82%"),
                new("Avg loss", "$98", "-0.56%")
            },
            EquityCurve: new List<int>
            {
                24, 28, 26, 30, 33, 37, 35, 41, 45, 47, 50, 56, 60, 58, 62, 66, 70,
                74, 72, 76, 81, 84, 88, 92, 95
            },
            RecentRuns: new List<RunDto>
            {
                new("T-9021", "Trend Ride v2", "+5.4%", 98, "Passed", "3h 14m"),
                new("T-9018", "London Breakout", "+2.1%", 62, "Running", "1h 02m"),
                new("T-9012", "Mean Revert EMA", "-1.4%", 44, "Failed", "2h 18m")
            },
            StrategyPreview: @"{
  ""name"": ""Trend Ride v2"",
  ""risk"": {
    ""type"": ""percent"",
    ""value"": 1.0
  },
  ""entry"": [
    ""ema(55) > ema(200)"",
    ""rsi(14) > 55"",
    ""close > sma(20)""
  ],
  ""exit"": [
    ""rr(1,2)"",
    ""trail(atr(14), 1)""
  ]
}"
        );
    }
}
