using BookLibrary.Infrastructure.Persistence;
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

// Модульна реєстрація залежностей по шарах (Composition Root)
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

var app = builder.Build();

// Ініціалізація SQLite БД та початкових даних при першому запуску
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<BookLibraryDbContext>();
    await BookLibraryDatabaseSeeder.InitializeAsync(dbContext);
}

app.UseMiddleware<DomainExceptionMiddleware>();

app.MapGet("/", () => Results.Ok(new
{
    Project = "BookLibrary API (ПР №6 — DTO & Layer Mapping)",
    Persistence = "EF Core + SQLite (IUnitOfWork + Scoped Repositories)",
    Mapping = "Dedicated Transient Mappers (IBookMapper, IMemberMapper, ILoanMapper)",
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
        "GET  /api/activity/analytics",
        "GET  /api/diagnostics/lifetimes"
    }
}));

app.MapControllers();

app.Run();
