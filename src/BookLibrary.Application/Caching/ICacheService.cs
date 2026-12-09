namespace BookLibrary.Application.Caching;

/// <summary>
/// Абстракція сервісу кешування на прикладному рівні (DIP).
/// Дозволяє змінювати провайдер кешу (Memcached, Redis, In-Memory) без зміни бізнес-логіки.
/// </summary>
public interface ICacheService
{
    Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default);
    Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken cancellationToken = default);
    Task RemoveAsync(string key, CancellationToken cancellationToken = default);
}

public sealed record CacheMetricsSnapshot(
    string ConfiguredProvider,
    int DefaultTtlSeconds,
    long Hits,
    long Misses,
    long Invalidations,
    long MemcachedFallbacks);

/// <summary>
/// Інтерфейс для перегляду діагностичних метрик кешування (ISP).
/// </summary>
public interface ICacheMetricsReader
{
    CacheMetricsSnapshot GetSnapshot();
}
