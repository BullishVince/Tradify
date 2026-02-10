using tradify_api.Models;
using tradify_api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddSingleton<MockBacktestData>();
builder.Services.AddSingleton<BacktestRunner>();

var app = builder.Build();

app.UseCors("frontend");

app.MapGet("/api/health", () => Results.Ok(new HealthStatus("ok", DateTimeOffset.UtcNow)));

app.MapGet("/api/overview", (BacktestRunner runner) => Results.Ok(runner.GetOverview()));

app.MapGet("/api/strategies", (BacktestRunner runner) => Results.Ok(runner.GetStrategyIds()));

app.MapPost("/api/backtests/run", (BacktestRequest request, BacktestRunner runner) =>
    Results.Ok(runner.Run(request)));

app.Run();
