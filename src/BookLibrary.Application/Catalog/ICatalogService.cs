using BookLibrary.Application.Catalog.Dtos;

namespace BookLibrary.Application.Catalog;

/// <summary>
/// Абстракція сервісу каталогу книг: приймає та повертає виключно спеціалізовані DTO.
/// </summary>
public interface ICatalogService
{
    Task<IReadOnlyList<BookListItemDto>> GetAllBooksAsync(CancellationToken cancellationToken = default);
    Task<BookDetailsDto?> GetBookByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<BookDetailsDto> AddBookAsync(CreateBookRequestDto request, CancellationToken cancellationToken = default);
    Task<BookDetailsDto> AddBookCopiesAsync(Guid bookId, AddBookCopiesRequestDto request, CancellationToken cancellationToken = default);
}
