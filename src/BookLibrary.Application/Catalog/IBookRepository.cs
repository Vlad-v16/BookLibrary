using BookLibrary.Domain.Catalog;

namespace BookLibrary.Application.Catalog;

/// <summary>
/// Абстракція репозиторію каталогу книг (визначена на прикладному рівні, реалізується в Infrastructure).
/// </summary>
public interface IBookRepository
{
    Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Book?> GetByIsbnAsync(Isbn isbn, CancellationToken cancellationToken = default);
    Task AddAsync(Book book, CancellationToken cancellationToken = default);
    Task UpdateAsync(Book book, CancellationToken cancellationToken = default);
}
