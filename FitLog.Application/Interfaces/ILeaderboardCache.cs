namespace FitLog.Application.Interfaces;

public interface ILeaderboardCache
{
    bool TryGet<T>(string key, out T value, out DateTime computedAtUtc) where T : class;
    void Set<T>(string key, T value) where T : class;
    void InvalidateAll();
}

public static class LeaderboardCacheKeys
{
    public const string Distance = "leaderboard:distance";
    public const string Streak = "leaderboard:streak";
    public const string DevelopmentScore = "leaderboard:development-score";
    public static readonly string[] All = { Distance, Streak, DevelopmentScore };
}