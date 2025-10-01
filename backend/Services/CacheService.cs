using System.Collections.Concurrent;
using GastonCalendarApi.Models;
using Microsoft.Extensions.Options;

namespace GastonCalendarApi.Services;

public class CacheService
{
    private readonly SecurityConfig _securityConfig;
    private readonly ILogger<CacheService> _logger;
    private static readonly ConcurrentDictionary<string, CacheItem<object>> _cache = new();

    public CacheService(IOptions<SecurityConfig> securityConfig, ILogger<CacheService> logger)
    {
        _securityConfig = securityConfig.Value;
        _logger = logger;
    }

    public T? Get<T>(string key) where T : class
    {
        if (_cache.TryGetValue(key, out var item))
        {
            if (DateTime.UtcNow <= item.ExpiryTime)
            {
                return item.Value as T;
            }

            // Remove expired item
            _cache.TryRemove(key, out _);
        }

        return null;
    }

    public void Set<T>(string key, T value, TimeSpan? customExpiry = null) where T : class
    {
        var expiry = customExpiry ?? TimeSpan.FromMinutes(_securityConfig.CacheExpiryMinutes);
        var cacheItem = new CacheItem<object>
        {
            Value = value,
            ExpiryTime = DateTime.UtcNow.Add(expiry)
        };

        _cache.AddOrUpdate(key, cacheItem, (k, v) => cacheItem);

        _logger.LogDebug("Cached item with key: {Key}, expiry: {Expiry}", key, cacheItem.ExpiryTime);
    }

    public void Remove(string key)
    {
        _cache.TryRemove(key, out _);
    }

    public void ClearExpired()
    {
        var now = DateTime.UtcNow;
        var expiredKeys = _cache
            .Where(kvp => now > kvp.Value.ExpiryTime)
            .Select(kvp => kvp.Key)
            .ToList();

        foreach (var key in expiredKeys)
        {
            _cache.TryRemove(key, out _);
        }

        if (expiredKeys.Count > 0)
        {
            _logger.LogDebug("Cleared {Count} expired cache items", expiredKeys.Count);
        }
    }
}

public class CacheItem<T>
{
    public T? Value { get; set; }
    public DateTime ExpiryTime { get; set; }
}
