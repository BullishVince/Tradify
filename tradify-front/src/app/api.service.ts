import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable, catchError, map, of } from 'rxjs';

export interface MetricDto {
  label: string;
  value: string;
}

export interface RuleDto {
  label: string;
  value: string;
}

export interface IndicatorDto {
  name: string;
  detail: string;
  enabled: boolean;
}

export interface StatDto {
  label: string;
  value: string;
  sub: string;
}

export interface RunDto {
  id: string;
  strategy: string;
  result: string;
  trades: number;
  status: string;
  duration: string;
}

export interface BacktestOverview {
  quickMetrics: MetricDto[];
  rules: RuleDto[];
  indicators: IndicatorDto[];
  entryRules: string[];
  exitRules: string[];
  stats: StatDto[];
  equityCurve: number[];
  recentRuns: RunDto[];
  strategyPreview: string;
}

export interface HealthStatus {
  status: string;
  timestamp: string;
}

export interface BacktestRequest {
  startingCapital: number;
  riskPerTradePercent: number;
  dailyDrawdownLimitPercent: number;
  maxDrawdownLimitPercent: number;
  profitTargetPercent: number;
  strategyName: string;
  strategyId: string;
  startDate: string;
  endDate: string;
}

@Injectable({
  providedIn: 'root',
})
export class ApiService {
  private readonly baseUrl = 'http://localhost:5000';

  constructor(private readonly http: HttpClient) {}

  getHealth(): Observable<HealthStatus> {
    return this.http.get<HealthStatus>(`${this.baseUrl}/api/health`);
  }

  getOverview(): Observable<BacktestOverview> {
    return this.http.get<BacktestOverview>(`${this.baseUrl}/api/overview`);
  }

  getStrategies(): Observable<string[]> {
    return this.http.get<string[]>(`${this.baseUrl}/api/strategies`);
  }

  runBacktest(request: BacktestRequest): Observable<BacktestOverview> {
    return this.http.post<BacktestOverview>(
      `${this.baseUrl}/api/backtests/run`,
      request,
    );
  }

  getConnectionState(): Observable<'online' | 'offline'> {
    return this.getHealth().pipe(
      map(() => 'online' as const),
      catchError(() => of('offline' as const)),
    );
  }
}
