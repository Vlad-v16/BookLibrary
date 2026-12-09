namespace BookLibrary.Application.Catalog;

/// <summary>
/// Абстракція сервісу каталогу книг (Dependency Inversion Principle — контролери залежать від інтерфейсу).
/// </summary>
public interface ICatalogService
{
    Task<IReadOnlyList<BookSummary>> GetAllBooksAsync(CancellationToken cancellationToken = default);
    Task<BookSummary?> GetBookByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<BookSummary> AddBookAsync(CreateBookCommand command, CancellationToken cancellationToken = default);
    Task<BookSummary> AddBookCopiesAsync(Guid bookId, int count, CancellationToken cancellationToken = default);
}
