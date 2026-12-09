using BookLibrary.Application.Analytics;
using BookLibrary.Application.Catalog;
using BookLibrary.Application.Common;
using BookLibrary.Application.Events;
using BookLibrary.Application.Integration;
using BookLibrary.Application.Lending;
using BookLibrary.Application.Lending.Contracts;
using BookLibrary.Application.Notifications;
using BookLibrary.Infrastructure.Events;
using BookLibrary.Infrastructure.Integration;
using BookLibrary.Infrastructure.Persistence;
using BookLibrary.Infrastructure.Time;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary.WebApi.DependencyInjection;

/// <summary>
/// Реєстрація інфраструктурних реалізацій абстракцій у DI-контейнері (Composition Root).
/// З ПР №5 репозиторії та Unit of Work працюють через EF Core (SQLite) з життєвим циклом Scoped.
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
