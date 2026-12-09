using BookLibrary.Application.Analytics;
using BookLibrary.Application.Catalog;
using BookLibrary.Application.Catalog.Mapping;
using BookLibrary.Application.Catalog.Validators;
using BookLibrary.Application.Common;
using BookLibrary.Application.Diagnostics;
using BookLibrary.Application.Events;
using BookLibrary.Application.Lending;
using BookLibrary.Application.Lending.Mapping;
using BookLibrary.Application.Notifications;
using BookLibrary.Domain.Catalog.Events;
using BookLibrary.Domain.Lending.Events;
using BookLibrary.Domain.Lending.Policies;
using FluentValidation;

namespace BookLibrary.WebApi.DependencyInjection;

/// <summary>
/// Реєстрація компонентів прикладного та доменного рівнів у DI-контейнері (Composition Root).
/// Чітко розмежовує життєві цикли Transient, Scoped та Singleton.
/// </summary>
public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Singleton: незмінні доменні політики без стану та їх резолвер
        services.AddSingleton<ILoanPolicy, StandardLoanPolicy>();
        services.AddSingleton<ILoanPolicy, StudentLoanPolicy>();
        services.AddSingleton<ILoanPolicy, ResearcherLoanPolicy>();
        services.AddSingleton<ILoanPolicyResolver, LoanPolicyResolver>();

        // Transient: легковагові stateless-компоненти (мапери DTO та форматер сповіщень)
        services.AddTransient<IBookMapper, BookMapper>();
        services.AddTransient<IMemberMapper, MemberMapper>();
        services.AddTransient<ILoanMapper, LoanMapper>();
        services.AddTransient<INotificationMessageFormatter, NotificationMessageFormatter>();

        // Scoped: валідатори FluentValidation (ПР №8 — автоматичний пошук в збірці Application)
        services.AddValidatorsFromAssemblyContaining<CreateBookRequestValidator>(ServiceLifetime.Scoped);

        // Scoped: контекст трасування запиту (X-Correlation-Id)
        services.AddScoped<ICorrelationContext, CorrelationContext>();

        // Scoped: сервіси прикладного рівня (один екземпляр на HTTP-запит)
        services.AddScoped<ICatalogService, CatalogService>();
        services.AddScoped<IMemberService, MemberService>();
        services.AddScoped<ILoanService, LoanService>();

        // Scoped: обробники доменних подій (Consumers)
        services.AddScoped<IEventHandler<BookAddedEvent>, BookAddedAnalyticsHandler>();
        services.AddScoped<IEventHandler<BookBorrowedEvent>, BookBorrowedNotificationHandler>();
        services.AddScoped<IEventHandler<BookBorrowedEvent>, BookBorrowedAnalyticsHandler>();
        services.AddScoped<IEventHandler<BookReturnedEvent>, BookReturnedNotificationHandler>();
        services.AddScoped<IEventHandler<BookReturnedEvent>, BookReturnedAnalyticsHandler>();

        // Демонстрація трьох життєвих циклів DI (Transient, Scoped, Singleton)
        services.AddTransient<ITransientOperationId, OperationIdInstance>();
        services.AddScoped<IScopedOperationId, OperationIdInstance>();
        services.AddSingleton<ISingletonOperationId, OperationIdInstance>();
        services.AddTransient<ILifetimeObserver, LifetimeObserver>();

        return services;
    }
}
