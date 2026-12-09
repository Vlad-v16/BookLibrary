using BookLibrary.WebApi.DependencyInjection;
using BookLibrary.WebApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Сувора перевірка DI-контейнера під час старту: виявляє пропущені реєстрації та captive dependencies
builder.Host.UseDefaultServiceProvider(options =>
{
    options.ValidateScopes = true;
    options.ValidateOnBuild = true;
});

builder.Services.AddControllers();

// Модульна реєстрація залежностей по шарах (Composition Root, ПР №4)
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices();

var app = builder.Build();

app.UseMiddleware<DomainExceptionMiddleware>();

app.MapGet("/", () => Results.Ok(new
{
    Project = "BookLibrary API (ПР №4 — Dependency Injection & IoC)",
    BoundedContexts = new[] { "Catalog", "Lending" },
    DomainEvents = new[] { "BookAddedEvent", "BookBorrowedEvent", "BookReturnedEvent" },
    DiLifetimes = new[] { "Transient", "Scoped", "Singleton" },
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
        "GET  /api/activity/analytics",
        "GET  /api/diagnostics/lifetimes"
    }
}));

app.MapControllers();

app.Run();
