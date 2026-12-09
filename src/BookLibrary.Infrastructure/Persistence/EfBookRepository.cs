using BookLibrary.Application.Catalog;
using BookLibrary.Domain.Catalog;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary.Infrastructure.Persistence;

/// <summary>
/// EF Core реалізація репозиторію каталогу книг.
/// Не викликає SaveChangesAsync — фіксацією транзакції керує IUnitOfWork.
/// </summary>
public sealed class EfBookRepository : IBookRepository
{
    private readonly BookLibraryDbContext _dbContext;

    public EfBookRepository(BookLibraryDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Books
            .AsNoTracking()
            .OrderBy(b => b.Title)
            .ToListAsync(cancellationToken);
    }

    public Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _dbContext.Books.FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
    }

    public Task<Book?> GetByIsbnAsync(Isbn isbn, CancellationToken cancellationToken = default)
    {
        return _dbContext.Books.FirstOrDefaultAsync(b => b.Isbn == isbn, cancellationToken);
    }

    public async Task AddAsync(Book book, CancellationToken cancellationToken = default)
    {
        await _dbContext.Books.AddAsync(book, cancellationToken);
    }

    public Task UpdateAsync(Book book, CancellationToken cancellationToken = default)
    {
        if (_dbContext.Entry(book).State == EntityState.Detached)
        {
            _dbContext.Books.Update(book);
        }

        return Task.CompletedTask;
    }
}
