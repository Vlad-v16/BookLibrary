using BookLibrary.Application.Catalog;
using BookLibrary.Application.Lending.Contracts;

namespace BookLibrary.Infrastructure.Integration;

/// <summary>
/// Адаптер взаємодії між Bounded Context "Lending" та Bounded Context "Catalog".
/// Реалізує контракт ICatalogGateway, приховуючи деталі внутрішньої моделі Catalog від Lending.
/// </summary>
public sealed class CatalogContextGateway : ICatalogGateway
{
    private readonly IBookRepository _bookRepository;

    public CatalogContextGateway(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public async Task<CatalogBookInfo?> GetBookInfoAsync(Guid bookId, CancellationToken cancellationToken = default)
    {
        var book = await _bookRepository.GetByIdAsync(bookId, cancellationToken);
        return book is null
            ? null
            : new CatalogBookInfo(book.Id, book.Title, book.IsAvailable);
    }

    public async Task ReserveBookCopyAsync(Guid bookId, CancellationToken cancellationToken = default)
    {
        var book = await _bookRepository.GetByIdAsync(bookId, cancellationToken)
            ?? throw new KeyNotFoundException($"Книгу з ID '{bookId}' не знайдено в каталозі.");

        book.ReserveCopy();
        await _bookRepository.UpdateAsync(book, cancellationToken);
    }

    public async Task ReleaseBookCopyAsync(Guid bookId, CancellationToken cancellationToken = default)
    {
        var book = await _bookRepository.GetByIdAsync(bookId, cancellationToken)
            ?? throw new KeyNotFoundException($"Книгу з ID '{bookId}' не знайдено в каталозі.");

        book.ReleaseCopy();
        await _bookRepository.UpdateAsync(book, cancellationToken);
    }
}
