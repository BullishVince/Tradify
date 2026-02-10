namespace tradify_api.Models;

public record BacktestRequest(
    decimal StartingCapital,
    decimal RiskPerTradePercent,
    decimal DailyDrawdownLimitPercent,
    decimal MaxDrawdownLimitPercent,
    decimal ProfitTargetPercent,
    string StrategyName,
    string StrategyId,
    DateTime StartDate,
    DateTime EndDate
);
