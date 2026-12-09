using System.Text.Json;
using BookLibrary.Application.Caching;
using Enyim.Caching;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace BookLibrary.Infrastructure.Caching;

/// <summary>
/// Distributed-кеш на базі Memcached (EnyimMemcachedCore) із graceful fallback на IMemoryCache
/// у разі недоступності зовнішнього сервера Memcached (п. 9.4 методичних вказівок).
/// </summary>
public sealed class MemcachedCacheService : ICacheService, ICacheMetricsReader
{
    private readonly IMemcachedClient _memcachedClient;
    private readonly IMemoryCache _fallbackCache;
    private readonly ILogger<MemcachedCacheService> _logger;
    private readonly int _defaultTtlSeconds;

    private long _hits;
    private long _misses;
    private long _invalidations;
    private long _memcachedFallbacks;

    public MemcachedCacheService(
        IMemcachedClient memcachedClient,
        IMemoryCache fallbackCache,
        ILogger<MemcachedCacheService> logger,
        int defaultTtlSeconds = 60)
    {
        _memcachedClient = memcachedClient;
        _fallbackCache = fallbackCache;
        _logger = logger;
        _defaultTtlSeconds = defaultTtlSeconds;
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _memcachedClient.GetAsync<string>(key);
            if (result.Success && !string.IsNullOrEmpty(result.Value))
            {
                Interlocked.Increment(ref _hits);
                return JsonSerializer.Deserialize<T>(result.Value);
            }
        }
        catch (Exception ex)
        {
            Interlocked.Increment(ref _memcachedFallbacks);
            _logger.LogWarning(ex, "Memcached недоступний під час читання ключа '{Key}'. Використовується локальний fallback-кеш.", key);
        }

        // Graceful fallback на локальний IMemoryCache при недоступності Memcached
        if (_fallbackCache.TryGetValue<string>(key, out var fallbackJson) && !string.IsNullOrEmpty(fallbackJson))
        {
            Interlocked.Increment(ref _hits);
            return JsonSerializer.Deserialize<T>(fallbackJson);
        }

        Interlocked.Increment(ref _misses);
        return default;
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken cancellationToken = default)
    {
        var json = JsonSerializer.Serialize(value);
        var ttlSeconds = Math.Max(1, (int)ttl.TotalSeconds);
        var storedInMemcached = false;

        try
        {
            storedInMemcached = await _memcachedClient.SetAsync(key, json, ttlSeconds);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Memcached недоступний під час запису ключа '{Key}'. Запис виконано у fallback-кеш.", key);
        }

        if (!storedInMemcached)
        {
            Interlocked.Increment(ref _memcachedFallbacks);
            _fallbackCache.Set(key, json, ttl);
        }
    }

    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        Interlocked.Increment(ref _invalidations);
        _fallbackCache.Remove(key);

        try
        {
            await _memcachedClient.RemoveAsync(key);
        }
        catch (Exception ex)
        {
            Interlocked.Increment(ref _memcachedFallbacks);
            _logger.LogWarning(ex, "Memcached недоступний під час інвалідації ключа '{Key}'.", key);
        }
    }

    public CacheMetricsSnapshot GetSnapshot() => new(
        ConfiguredProvider: "Memcached (EnyimMemcachedCore) + In-Memory Graceful Fallback",
        DefaultTtlSeconds: _defaultTtlSeconds,
        Hits: Volatile.Read(ref _hits),
        Misses: Volatile.Read(ref _misses),
        Invalidations: Volatile.Read(ref _invalidations),
        MemcachedFallbacks: Volatile.Read(ref _memcachedFallbacks));
}
