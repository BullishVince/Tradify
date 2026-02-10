import { Component, OnDestroy, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Subscription, timer } from 'rxjs';
import {
  ApiService,
  BacktestRequest,
  IndicatorDto,
  MetricDto,
  RuleDto,
  RunDto,
  StatDto,
} from './api.service';

@Component({
  selector: 'tradify-root',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss',
})
export class AppComponent implements OnInit, OnDestroy {
  backendStatus: 'online' | 'offline' | 'checking' = 'checking';
  backendCheckedAt = 'Checking...';
  startDate = '2022-01-01';
  endDate = '2022-12-31';
  strategyId = 'gbpusd_trend_ride_v2';
  strategies: string[] = [];
  themeMode: 'light' | 'dark' = 'light';

  quickMetrics: MetricDto[] = [
    { label: 'Data range', value: '2022-01-01 to 2022-12-31' },
    { label: 'Pair', value: 'GBPUSD - M1' },
    { label: 'Bars', value: '515,000' },
    { label: 'Slippage', value: '0.2 pips' },
  ];

  rules: RuleDto[] = [
    { label: 'Daily drawdown', value: '5%' },
    { label: 'Max drawdown', value: '10%' },
    { label: 'Profit target', value: '10%' },
    { label: 'Trading days', value: '10 min' },
  ];

  indicators: IndicatorDto[] = [
    { name: 'SMA', detail: '20, 50, 200', enabled: true },
    { name: 'EMA', detail: '21, 55', enabled: true },
    { name: 'RSI', detail: '14, 30-70 bands', enabled: true },
    { name: 'MACD', detail: '12-26-9', enabled: false },
    { name: 'Bollinger Bands', detail: '20, 2 dev', enabled: true },
  ];

  entryRules = [
    'Trend filter: EMA 55 above EMA 200',
    'Momentum: RSI above 55',
    'Price action: closes above SMA 20',
    'Spread check: < 1.5 pips',
  ];

  exitRules = [
    'Take profit: 1:2 risk-reward',
    'Stop loss: swing low/high',
    'Time stop: 6 hours',
    'Trailing stop: 1 ATR',
  ];

  stats: StatDto[] = [
    { label: 'Net profit', value: '+18.6%', sub: '$9,320' },
    { label: 'Max drawdown', value: '-4.2%', sub: '$2,110' },
    { label: 'Win rate', value: '54%', sub: '182 / 338' },
    { label: 'Profit factor', value: '1.62', sub: 'avg win 1.9R' },
    { label: 'Avg win', value: '$142', sub: '0.82%' },
    { label: 'Avg loss', value: '$98', sub: '-0.56%' },
  ];

  equityCurve = [
    24, 28, 26, 30, 33, 37, 35, 41, 45, 47, 50, 56, 60, 58, 62, 66, 70, 74, 72,
    76, 81, 84, 88, 92, 95,
  ];

  recentRuns: RunDto[] = [
    {
      id: 'T-9021',
      strategy: 'Trend Ride v2',
      result: '+5.4%',
      trades: 98,
      status: 'Passed',
      duration: '3h 14m',
    },
    {
      id: 'T-9018',
      strategy: 'London Breakout',
      result: '+2.1%',
      trades: 62,
      status: 'Running',
      duration: '1h 02m',
    },
    {
      id: 'T-9012',
      strategy: 'Mean Revert EMA',
      result: '-1.4%',
      trades: 44,
      status: 'Failed',
      duration: '2h 18m',
    },
  ];

  strategyPreview = `{
  "name": "Trend Ride v2",
  "risk": {
    "type": "percent",
    "value": 1.0
  },
  "entry": [
    "ema(55) > ema(200)",
    "rsi(14) > 55",
    "close > sma(20)"
  ],
  "exit": [
    "rr(1,2)",
    "trail(atr(14), 1)"
  ]
}`;

  private healthSubscription?: Subscription;

  constructor(private readonly apiService: ApiService) {}

  ngOnInit(): void {
    this.refreshOverview();
    this.loadStrategies();
    this.healthSubscription = timer(0, 5000).subscribe(() => {
      this.checkBackendStatus();
    });
  }

  ngOnDestroy(): void {
    this.healthSubscription?.unsubscribe();
  }

  private refreshOverview(): void {
    this.apiService.getOverview().subscribe({
      next: (overview) => this.applyOverview(overview),
    });
  }

  private loadStrategies(): void {
    this.apiService.getStrategies().subscribe({
      next: (strategies) => {
        this.strategies = strategies;
        if (strategies.length > 0 && !strategies.includes(this.strategyId))
        {
          this.strategyId = strategies[0];
        }
      },
    });
  }

  private checkBackendStatus(): void {
    this.apiService.getConnectionState().subscribe((state) => {
      this.backendStatus = state;
      this.backendCheckedAt = new Date().toLocaleTimeString();
    });
  }

  onRunBacktest(): void {
    const request: BacktestRequest = {
      startingCapital: 50_000,
      riskPerTradePercent: 1.0,
      dailyDrawdownLimitPercent: 5.0,
      maxDrawdownLimitPercent: 10.0,
      profitTargetPercent: 10.0,
      strategyName: 'Trend Ride v2',
      strategyId: this.strategyId,
      startDate: this.startDate,
      endDate: this.endDate,
    };

    this.apiService.runBacktest(request).subscribe({
      next: (overview) => this.applyOverview(overview),
    });
  }

  toggleTheme(): void {
    this.themeMode = this.themeMode === 'light' ? 'dark' : 'light';
    document.body.classList.toggle('theme-dark', this.themeMode === 'dark');
  }

  private applyOverview(overview: {
    quickMetrics: MetricDto[];
    rules: RuleDto[];
    indicators: IndicatorDto[];
    entryRules: string[];
    exitRules: string[];
    stats: StatDto[];
    equityCurve: number[];
    recentRuns: RunDto[];
    strategyPreview: string;
  }): void {
    this.quickMetrics = overview.quickMetrics;
    this.rules = overview.rules;
    this.indicators = overview.indicators;
    this.entryRules = overview.entryRules;
    this.exitRules = overview.exitRules;
    this.stats = overview.stats;
    this.equityCurve = overview.equityCurve;
    this.recentRuns = overview.recentRuns;
    this.strategyPreview = overview.strategyPreview;
  }
}
