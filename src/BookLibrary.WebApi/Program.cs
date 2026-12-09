using BookLibrary.Application.Analytics;
using BookLibrary.Application.Catalog;
using BookLibrary.Application.Common;
using BookLibrary.Application.Events;
using BookLibrary.Application.Lending;
using BookLibrary.Application.Lending.Contracts;
using BookLibrary.Application.Notifications;
using BookLibrary.Domain.Catalog.Events;
using BookLibrary.Domain.Lending.Events;
using BookLibrary.Domain.Lending.Policies;
using BookLibrary.Infrastructure.Events;
using BookLibrary.Infrastructure.Integration;
using BookLibrary.Infrastructure.Persistence;
using BookLibrary.Infrastructure.Time;
using BookLibrary.WebApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Інфраструктура (In-Memory сховища та системний час — DIP)
builder.Services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
builder.Services.AddSingleton<IBookRepository, InMemoryBookRepository>();
builder.Services.AddSingleton<IMemberRepository, InMemoryMemberRepository>();
builder.Services.AddSingleton<ILoanRepository, InMemoryLoanRepository>();

// ISP: один екземпляр сховища обслуговує розділені Reader/Writer інтерфейси
builder.Services.AddSingleton<InMemoryNotificationStore>();
builder.Services.AddSingleton<INotificationReader>(sp => sp.GetRequiredService<InMemoryNotificationStore>());
builder.Services.AddSingleton<INotificationWriter>(sp => sp.GetRequiredService<InMemoryNotificationStore>());

builder.Services.AddSingleton<InMemoryLibraryAnalyticsStore>();
builder.Services.AddSingleton<ILibraryAnalyticsReader>(sp => sp.GetRequiredService<InMemoryLibraryAnalyticsStore>());
builder.Services.AddSingleton<ILibraryAnalyticsWriter>(sp => sp.GetRequiredService<InMemoryLibraryAnalyticsStore>());

// OCP + LSP: політики видачі книг за категорією читача
builder.Services.AddSingleton<ILoanPolicy, StandardLoanPolicy>();
builder.Services.AddSingleton<ILoanPolicy, StudentLoanPolicy>();
builder.Services.AddSingleton<ILoanPolicy, ResearcherLoanPolicy>();
builder.Services.AddSingleton<ILoanPolicyResolver, LoanPolicyResolver>();

// Подієво-орієнтована шина (Event-Driven Design, ПР №2)
builder.Services.AddScoped<IEventBus, InProcessEventBus>();
builder.Services.AddScoped<IEventHandler<BookAddedEvent>, BookAddedAnalyticsHandler>();
builder.Services.AddScoped<IEventHandler<BookBorrowedEvent>, BookBorrowedNotificationHandler>();
builder.Services.AddScoped<IEventHandler<BookBorrowedEvent>, BookBorrowedAnalyticsHandler>();
builder.Services.AddScoped<IEventHandler<BookReturnedEvent>, BookReturnedNotificationHandler>();
builder.Services.AddScoped<IEventHandler<BookReturnedEvent>, BookReturnedAnalyticsHandler>();

// Контракт взаємодії між Bounded Contexts (Lending -> Catalog)
builder.Services.AddScoped<ICatalogGateway, CatalogContextGateway>();

// SRP + DIP: розділені сервіси прикладного рівня за інтерфейсами
builder.Services.AddScoped<ICatalogService, CatalogService>();
builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddScoped<ILoanService, LoanService>();

var app = builder.Build();

app.UseMiddleware<DomainExceptionMiddleware>();

app.MapGet("/", () => Results.Ok(new
{
    Project = "BookLibrary API (ПР №3 — SOLID Principles)",
    BoundedContexts = new[] { "Catalog", "Lending" },
    DomainEvents = new[] { "BookAddedEvent", "BookBorrowedEvent", "BookReturnedEvent" },
    LoanPolicies = new[] { "Standard (3 books / 14d)", "Student (5 books / 21d)", "Researcher (10 books / 30d)" },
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
