using BookLibrary.Application.Common;
using BookLibrary.Application.Events;
using BookLibrary.Domain.Catalog;
using BookLibrary.Domain.Catalog.Events;
using BookLibrary.Domain.Common;

namespace BookLibrary.Application.Catalog;

/// <summary>
/// Сервіс прикладного рівня для Bounded Context "Catalog".
/// Реалізує ICatalogService та отримує час через IDateTimeProvider (DIP).
/// </summary>
public sealed class CatalogService : ICatalogService
{
    private readonly IBookRepository _bookRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEventBus _eventBus;
    private readonly IDateTimeProvider _dateTimeProvider;

    public CatalogService(
        IBookRepository bookRepository,
        IUnitOfWork unitOfWork,
        IEventBus eventBus,
        IDateTimeProvider dateTimeProvider)
    {
        _bookRepository = bookRepository;
        _unitOfWork = unitOfWork;
        _eventBus = eventBus;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<IReadOnlyList<BookSummary>> GetAllBooksAsync(CancellationToken cancellationToken = default)
    {
        var books = await _bookRepository.GetAllAsync(cancellationToken);
        return books.Select(ToSummary).ToList();
    }

    public async Task<BookSummary?> GetBookByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var book = await _bookRepository.GetByIdAsync(id, cancellationToken);
        return book is null ? null : ToSummary(book);
    }

    public async Task<BookSummary> AddBookAsync(CreateBookCommand command, CancellationToken cancellationToken = default)
    {
        var isbn = Isbn.Create(command.Isbn);

        var existing = await _bookRepository.GetByIsbnAsync(isbn, cancellationToken);
        if (existing is not null)
        {
            throw new DomainException($"Книга з ISBN '{isbn.Value}' вже існує в каталозі.");
        }

        var book = Book.Create(command.Title, command.Author, isbn, command.TotalCopies);
        await _bookRepository.AddAsync(book, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _eventBus.PublishAsync(
            new BookAddedEvent(book.Id, book.Title, book.Author, book.TotalCopies, _dateTimeProvider.UtcNow),
            cancellationToken);

        return ToSummary(book);
    }

    public async Task<BookSummary> AddBookCopiesAsync(Guid bookId, int count, CancellationToken cancellationToken = default)
    {
        var book = await _bookRepository.GetByIdAsync(bookId, cancellationToken)
            ?? throw new KeyNotFoundException($"Книгу з ID '{bookId}' не знайдено.");

        book.AddCopies(count);
        await _bookRepository.UpdateAsync(book, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToSummary(book);
    }

    private static BookSummary ToSummary(Book book) => new(
        book.Id,
        book.Title,
        book.Author,
        book.Isbn.Value,
        book.TotalCopies,
        book.AvailableCopies,
        book.IsAvailable);
}
