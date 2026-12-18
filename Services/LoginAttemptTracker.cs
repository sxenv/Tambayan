using Microsoft.Extensions.Caching.Memory;

namespace Tambayan.Services;

// In-memory only (no database change / no migration needed).
// Counters reset if the app restarts, which is fine for this project.
public class LoginAttemptTracker(IMemoryCache cache) : ILoginAttemptTracker
{
    public const int MaxAttempts = 5;
    private static readonly TimeSpan LockDuration = TimeSpan.FromMinutes(15);

    private readonly object _gate = new();

    private sealed class Entry
    {
        public int Failures { get; set; }
        public DateTimeOffset? LockedUntil { get; set; }
    }

    private static string CacheKey(string key) => $"login-attempts:{key}";

    public bool IsLockedOut(string key, out TimeSpan retryAfter)
    {
        retryAfter = TimeSpan.Zero;
        lock (_gate)
        {
            if (!cache.TryGetValue(CacheKey(key), out Entry? entry) || entry?.LockedUntil is null)
                return false;

            var remaining = entry.LockedUntil.Value - DateTimeOffset.UtcNow;
            if (remaining <= TimeSpan.Zero)
            {
                cache.Remove(CacheKey(key));
                return false;
            }

            retryAfter = remaining;
            return true;
        }
    }

    public int RegisterFailure(string key)
    {
        lock (_gate)
        {
            if (!cache.TryGetValue(CacheKey(key), out Entry? entry) || entry is null)
                entry = new Entry();

            entry.Failures++;
            if (entry.Failures >= MaxAttempts)
                entry.LockedUntil = DateTimeOffset.UtcNow.Add(LockDuration);

            cache.Set(CacheKey(key), entry, LockDuration);
            return Math.Max(0, MaxAttempts - entry.Failures);
        }
    }

    public void Reset(string key)
    {
        lock (_gate)
        {
            cache.Remove(CacheKey(key));
        }
    }
}
