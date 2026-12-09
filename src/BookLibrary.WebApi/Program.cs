using BookLibrary.Application.Catalog;
using BookLibrary.Application.Lending;
using BookLibrary.Application.Lending.Contracts;
using BookLibrary.Infrastructure.Integration;
using BookLibrary.Infrastructure.Persistence;
using BookLibrary.WebApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Інфраструктура (In-Memory сховища на етапі ПР №1)
builder.Services.AddSingleton<IBookRepository, InMemoryBookRepository>();
builder.Services.AddSingleton<IMemberRepository, InMemoryMemberRepository>();
builder.Services.AddSingleton<ILoanRepository, InMemoryLoanRepository>();

// Контракт взаємодії між Bounded Contexts (Lending -> Catalog)
builder.Services.AddScoped<ICatalogGateway, CatalogContextGateway>();

// Сервіси прикладного рівня (Use Cases)
builder.Services.AddScoped<CatalogService>();
builder.Services.AddScoped<LendingService>();

var app = builder.Build();

app.UseMiddleware<DomainExceptionMiddleware>();

app.MapGet("/", () => Results.Ok(new
{
    Project = "BookLibrary API (ПР №1 — Clean Architecture & DDD)",
    BoundedContexts = new[] { "Catalog", "Lending" },
    Endpoints = new[]
    {
        "GET  /api/books",
        "POST /api/books",
        "POST /api/books/{id}/copies",
        "GET  /api/members",
        "POST /api/members",
        "GET  /api/loans",
        "POST /api/loans",
        "POST /api/loans/{id}/return"
    }
}));

app.MapControllers();

app.Run();
