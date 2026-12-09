using BookLibrary.Application.Analytics;
using BookLibrary.Application.Catalog;
using BookLibrary.Application.Events;
using BookLibrary.Application.Lending;
using BookLibrary.Application.Lending.Contracts;
using BookLibrary.Application.Notifications;
using BookLibrary.Domain.Catalog.Events;
using BookLibrary.Domain.Lending.Events;
using BookLibrary.Infrastructure.Events;
using BookLibrary.Infrastructure.Integration;
using BookLibrary.Infrastructure.Persistence;
using BookLibrary.WebApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Інфраструктура (In-Memory сховища)
builder.Services.AddSingleton<IBookRepository, InMemoryBookRepository>();
builder.Services.AddSingleton<IMemberRepository, InMemoryMemberRepository>();
builder.Services.AddSingleton<ILoanRepository, InMemoryLoanRepository>();
builder.Services.AddSingleton<INotificationStore, InMemoryNotificationStore>();
builder.Services.AddSingleton<ILibraryAnalyticsStore, InMemoryLibraryAnalyticsStore>();

// Подієво-орієнтована шина (Event-Driven Design, ПР №2)
builder.Services.AddScoped<IEventBus, InProcessEventBus>();
builder.Services.AddScoped<IEventHandler<BookAddedEvent>, BookAddedAnalyticsHandler>();
builder.Services.AddScoped<IEventHandler<BookBorrowedEvent>, BookBorrowedNotificationHandler>();
builder.Services.AddScoped<IEventHandler<BookBorrowedEvent>, BookBorrowedAnalyticsHandler>();
builder.Services.AddScoped<IEventHandler<BookReturnedEvent>, BookReturnedNotificationHandler>();
builder.Services.AddScoped<IEventHandler<BookReturnedEvent>, BookReturnedAnalyticsHandler>();

// Контракт взаємодії між Bounded Contexts (Lending -> Catalog)
builder.Services.AddScoped<ICatalogGateway, CatalogContextGateway>();

// Сервіси прикладного рівня (Use Cases / Event Producers)
builder.Services.AddScoped<CatalogService>();
builder.Services.AddScoped<LendingService>();

var app = builder.Build();

app.UseMiddleware<DomainExceptionMiddleware>();

app.MapGet("/", () => Results.Ok(new
{
    Project = "BookLibrary API (ПР №2 — Event-Driven Design)",
    BoundedContexts = new[] { "Catalog", "Lending" },
    DomainEvents = new[] { "BookAddedEvent", "BookBorrowedEvent", "BookReturnedEvent" },
    Endpoints = new[]
    {
        "GET  /api/books",
        "POST /api/books",
        "POST /api/books/{id}/copies",
        "GET  /api/members",
        "POST /api/members",
        "GET  /api/loans",
        "POST /api/loans",
        "POST /api/loans/{id}/return",
        "GET  /api/activity/notifications",
        "GET  /api/activity/analytics"
    }
}));

app.MapControllers();

app.Run();
