using BookLibrary.Domain.Catalog;
using BookLibrary.Domain.Lending;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary.Infrastructure.Persistence;

/// <summary>
/// Ініціалізує SQLite-базу даних та наповнює її початковими демонстраційними даними при першому запуску.
/// </summary>
public static class BookLibraryDatabaseSeeder
{
    public static async Task InitializeAsync(BookLibraryDbContext dbContext, CancellationToken cancellationToken = default)
    {
        await dbContext.Database.EnsureCreatedAsync(cancellationToken);

        // Забезпечує сумісність із уже існуючим файлом SQLite, створеним у попередніх практичних роботах
        await dbContext.Database.ExecuteSqlRawAsync(
            """
            CREATE TABLE IF NOT EXISTS "OutboxMessages" (
                "Id" TEXT NOT NULL CONSTRAINT "PK_OutboxMessages" PRIMARY KEY,
                "EventType" TEXT NOT NULL,
                "PayloadJson" TEXT NOT NULL,
                "CorrelationId" TEXT NOT NULL,
                "OccurredAtUtc" TEXT NOT NULL,
                "ProcessedAtUtc" TEXT NULL
            );
            """,
            cancellationToken);

        if (!await dbContext.Books.AnyAsync(cancellationToken))
        {
            var initialBooks = new[]
            {
                Book.Create("Clean Architecture", "Robert C. Martin", Isbn.Create("978-0-13-449416-6"), 3),
                Book.Create("Domain-Driven Design", "Eric Evans", Isbn.Create("978-0-321-12521-7"), 2),
                Book.Create("Тіні забутих предків", "Михайло Коцюбинський", Isbn.Create("978-617-12-8352-7"), 2)
            };

            await dbContext.Books.AddRangeAsync(initialBooks, cancellationToken);
        }

        if (!await dbContext.Members.AnyAsync(cancellationToken))
        {
            var demoMember = Member.Register("Олена Коваленко", Email.Create("olena.kovalenko@example.com"));
            await dbContext.Members.AddAsync(demoMember, cancellationToken);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
