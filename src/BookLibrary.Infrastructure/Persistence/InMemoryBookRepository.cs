using System.Collections.Concurrent;
using BookLibrary.Application.Catalog;
using BookLibrary.Domain.Catalog;

namespace BookLibrary.Infrastructure.Persistence;

/// <summary>
/// In-memory реалізація репозиторію каталогу книг (для ПР №1; у ПР №5 буде замінена на EF Core + БД).
/// </summary>
public sealed class InMemoryBookRepository : IBookRepository
{
    private readonly ConcurrentDictionary<Guid, Book> _books = new();

    public InMemoryBookRepository()
    {
        SeedInitialBooks();
    }

    public Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Book> result = _books.Values.OrderBy(b => b.Title).ToList();
        return Task.FromResult(result);
    }

    public Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _books.TryGetValue(id, out var book);
        return Task.FromResult(book);
    }

    public Task<Book?> GetByIsbnAsync(Isbn isbn, CancellationToken cancellationToken = default)
    {
        var book = _books.Values.FirstOrDefault(b => b.Isbn == isbn);
        return Task.FromResult(book);
    }

    public Task AddAsync(Book book, CancellationToken cancellationToken = default)
    {
        _books[book.Id] = book;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Book book, CancellationToken cancellationToken = default)
    {
        _books[book.Id] = book;
        return Task.CompletedTask;
    }

    private void SeedInitialBooks()
    {
        var initialBooks = new[]
        {
            Book.Create("Clean Architecture", "Robert C. Martin", Isbn.Create("978-0-13-449416-6"), 3),
            Book.Create("Domain-Driven Design", "Eric Evans", Isbn.Create("978-0-321-12521-7"), 2),
            Book.Create("Тіні забутих предків", "Михайло Коцюбинський", Isbn.Create("978-617-12-8352-7"), 2)
        };

        foreach (var book in initialBooks)
        {
            _books[book.Id] = book;
        }
    }
}
