using FitLog.Application.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace FitLog.API.Services;

public class MemoryLeaderboardCache : ILeaderboardCache
{
    private static readonly TimeSpan Ttl = TimeSpan.FromMinutes(15);
    private readonly IMemoryCache _cache;
    public MemoryLeaderboardCache(IMemoryCache cache) { _cache = cache; }

    private sealed record Snapshot(object Value, DateTime ComputedAtUtc);

    public bool TryGet<T>(string key, out T value, out DateTime computedAtUtc) where T : class
    {
        if (_cache.TryGetValue(key, out Snapshot? snapshot) && snapshot is not null && snapshot.Value is T typed)
        {
            value = typed; computedAtUtc = snapshot.ComputedAtUtc; return true;
        }
        value = default!; computedAtUtc = default; return false;
    }

    public void Set<T>(string key, T value) where T : class =>
        _cache.Set(key, new Snapshot(value, DateTime.UtcNow),
            new MemoryCacheEntryOptions { AbsoluteExpirationRelativeToNow = Ttl });

    public void InvalidateAll()
    {
        foreach (var key in LeaderboardCacheKeys.All) _cache.Remove(key);
    }
}