using System.Diagnostics;
using FitLog.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace FitLog.API.Services;

public class LeaderboardRefreshWorker : BackgroundService
{
    private static readonly TimeSpan StartupDelay = TimeSpan.FromSeconds(15);
    private static readonly TimeSpan RefreshInterval = TimeSpan.FromMinutes(5);
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILeaderboardCache _cache;
    private readonly ILogger<LeaderboardRefreshWorker> _logger;

    public LeaderboardRefreshWorker(IServiceScopeFactory scopeFactory, ILeaderboardCache cache, ILogger<LeaderboardRefreshWorker> logger)
    { _scopeFactory = scopeFactory; _cache = cache; _logger = logger; }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await Task.Delay(StartupDelay, stoppingToken);
            using var timer = new PeriodicTimer(RefreshInterval);
            do { await RefreshAsync(stoppingToken); }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException) { }
    }

    private async Task RefreshAsync(CancellationToken stoppingToken)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var userService = scope.ServiceProvider.GetRequiredService<IUserService>();
            var sw = Stopwatch.StartNew();

            _cache.Set(LeaderboardCacheKeys.Distance, (await userService.GetWeeklyDistanceLeaderboardAsync()).ToList());
            _cache.Set(LeaderboardCacheKeys.Streak, (await userService.GetStreakLeaderboardAsync()).ToList());
            _cache.Set(LeaderboardCacheKeys.DevelopmentScore, (await userService.GetWeeklyDevelopmentScoreLeaderboardAsync()).ToList());

            sw.Stop();
            _logger.LogInformation("Liderlik tabloları yenilendi ({ElapsedMs} ms).", sw.ElapsedMilliseconds);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Liderlik tablosu arka plan yenilemesi başarısız oldu.");
        }
    }
}