using BookLibrary.Application.Analytics;
using BookLibrary.Application.Catalog;
using BookLibrary.Application.Common;
using BookLibrary.Application.Events;
using BookLibrary.Application.Lending;
using BookLibrary.Application.Lending.Contracts;
using BookLibrary.Application.Notifications;
using BookLibrary.Infrastructure.Events;
using BookLibrary.Infrastructure.Integration;
using BookLibrary.Infrastructure.Persistence;
using BookLibrary.Infrastructure.Time;

namespace BookLibrary.WebApi.DependencyInjection;

/// <summary>
/// Реєстрація інфраструктурних реалізацій абстракцій у DI-контейнері (Composition Root).
/// </summary>
public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        // Singleton: системний час та потокобезпечні in-memory сховища на час життя застосунку
        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
        services.AddSingleton<IBookRepository, InMemoryBookRepository>();
        services.AddSingleton<IMemberRepository, InMemoryMemberRepository>();
        services.AddSingleton<ILoanRepository, InMemoryLoanRepository>();

        // Singleton + ISP: єдиний екземпляр сховища обслуговує розділені Reader/Writer інтерфейси
        services.AddSingleton<InMemoryNotificationStore>();
        services.AddSingleton<INotificationReader>(sp => sp.GetRequiredService<InMemoryNotificationStore>());
        services.AddSingleton<INotificationWriter>(sp => sp.GetRequiredService<InMemoryNotificationStore>());

        services.AddSingleton<InMemoryLibraryAnalyticsStore>();
        services.AddSingleton<ILibraryAnalyticsReader>(sp => sp.GetRequiredService<InMemoryLibraryAnalyticsStore>());
        services.AddSingleton<ILibraryAnalyticsWriter>(sp => sp.GetRequiredService<InMemoryLibraryAnalyticsStore>());

        // Scoped: шина подій (працює в контексті поточного запиту, без captive dependencies) та міжконтекстний адаптер
        services.AddScoped<IEventBus, InProcessEventBus>();
        services.AddScoped<ICatalogGateway, CatalogContextGateway>();

        return services;
    }
}
