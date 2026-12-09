using BookLibrary.Application.Analytics;
using BookLibrary.Application.Caching;
using BookLibrary.Application.Catalog;
using BookLibrary.Application.Common;
using BookLibrary.Application.Events;
using BookLibrary.Application.Integration;
using BookLibrary.Application.Lending;
using BookLibrary.Application.Lending.Contracts;
using BookLibrary.Application.Notifications;
using BookLibrary.Infrastructure.Caching;
using BookLibrary.Infrastructure.Events;
using BookLibrary.Infrastructure.Integration;
using BookLibrary.Infrastructure.Persistence;
using BookLibrary.Infrastructure.Time;
using Enyim.Caching.Configuration;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary.WebApi.DependencyInjection;

/// <summary>
/// Реєстрація інфраструктурних реалізацій абстракцій у DI-контейнері (Composition Root).
/// З ПР №9 додано distributed-кешування на базі Memcached (EnyimMemcachedCore) із graceful fallback.
/// </summary>
public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("BookLibraryDb")
            ?? "Data Source=booklibrary.db";

        // Scoped: контекст БД EF Core, репозиторії та Unit of Work (одна транзакція на HTTP-запит)
        services.AddDbContext<BookLibraryDbContext>(options => options.UseSqlite(connectionString));
        services.AddScoped<IBookRepository, EfBookRepository>();
        services.AddScoped<IMemberRepository, EfMemberRepository>();
        services.AddScoped<ILoanRepository, EfLoanRepository>();
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();

        // Scoped + ISP: Transactional Outbox у межах тієї ж транзакції DbContext
        services.AddScoped<EfOutboxStore>();
        services.AddScoped<IOutboxWriter>(sp => sp.GetRequiredService<EfOutboxStore>());
        services.AddScoped<IOutboxReader>(sp => sp.GetRequiredService<EfOutboxStore>());

        // Distributed Caching: Memcached (EnyimMemcachedCore) + IMemoryCache graceful fallback (ПР №9)
        var memcachedHost = configuration["Caching:Memcached:Host"] ?? "127.0.0.1";
        var memcachedPort = int.TryParse(configuration["Caching:Memcached:Port"], out var parsedPort) ? parsedPort : 11211;
        var defaultTtlSeconds = int.TryParse(configuration["Caching:DefaultTtlSeconds"], out var parsedTtl) ? parsedTtl : 60;

        services.AddMemoryCache();
        services.AddEnyimMemcached(options =>
        {
            options.AddServer(memcachedHost, memcachedPort);
            options.SocketPool ??= new SocketPoolOptions();
            options.SocketPool.ConnectionTimeout = TimeSpan.FromMilliseconds(250);
            options.SocketPool.ReceiveTimeout = TimeSpan.FromMilliseconds(250);
            options.SocketPool.DeadTimeout = TimeSpan.FromSeconds(10);
        });

        services.AddSingleton(sp => new MemcachedCacheService(
            sp.GetRequiredService<Enyim.Caching.IMemcachedClient>(),
            sp.GetRequiredService<Microsoft.Extensions.Caching.Memory.IMemoryCache>(),
            sp.GetRequiredService<ILogger<MemcachedCacheService>>(),
            defaultTtlSeconds));
        services.AddSingleton<ICacheService>(sp => sp.GetRequiredService<MemcachedCacheService>());
        services.AddSingleton<ICacheMetricsReader>(sp => sp.GetRequiredService<MemcachedCacheService>());

        // Singleton: системний час та in-memory журнали сповіщень/аналітики
        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();

        services.AddSingleton<InMemoryNotificationStore>();
        services.AddSingleton<INotificationReader>(sp => sp.GetRequiredService<InMemoryNotificationStore>());
        services.AddSingleton<INotificationWriter>(sp => sp.GetRequiredService<InMemoryNotificationStore>());

        services.AddSingleton<InMemoryLibraryAnalyticsStore>();
        services.AddSingleton<ILibraryAnalyticsReader>(sp => sp.GetRequiredService<InMemoryLibraryAnalyticsStore>());
        services.AddSingleton<ILibraryAnalyticsWriter>(sp => sp.GetRequiredService<InMemoryLibraryAnalyticsStore>());

        // Scoped: шина подій та міжконтекстний адаптер
        services.AddScoped<IEventBus, InProcessEventBus>();
        services.AddScoped<ICatalogGateway, CatalogContextGateway>();

        return services;
    }
}
