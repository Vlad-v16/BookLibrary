using BookLibrary.Application.Catalog.Dtos;
using BookLibrary.Application.Catalog.Mapping;
using BookLibrary.Application.Common;
using BookLibrary.Application.Events;
using BookLibrary.Application.Integration;
using BookLibrary.Domain.Catalog;
using BookLibrary.Domain.Catalog.Events;
using BookLibrary.Domain.Common;

namespace BookLibrary.Application.Catalog;

/// <summary>
/// Сервіс прикладного рівня для Bounded Context "Catalog".
/// Делегує перетворення доменних сутностей у DTO спеціалізованому IBookMapper.
/// </summary>
public sealed class CatalogService : ICatalogService
{
    private readonly IBookRepository _bookRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBookMapper _bookMapper;
    private readonly IOutboxWriter _outboxWriter;
    private readonly IEventBus _eventBus;
    private readonly IDateTimeProvider _dateTimeProvider;

    public CatalogService(
        IBookRepository bookRepository,
        IUnitOfWork unitOfWork,
        IBookMapper bookMapper,
        IOutboxWriter outboxWriter,
        IEventBus eventBus,
        IDateTimeProvider dateTimeProvider)
    {
        _bookRepository = bookRepository;
        _unitOfWork = unitOfWork;
        _bookMapper = bookMapper;
        _outboxWriter = outboxWriter;
        _eventBus = eventBus;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<IReadOnlyList<BookListItemDto>> GetAllBooksAsync(CancellationToken cancellationToken = default)
    {
        var books = await _bookRepository.GetAllAsync(cancellationToken);
        return books.Select(_bookMapper.ToListItemDto).ToList();
    }

    public async Task<BookDetailsDto?> GetBookByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var book = await _bookRepository.GetByIdAsync(id, cancellationToken);
        return book is null ? null : _bookMapper.ToDetailsDto(book);
    }

    public async Task<BookDetailsDto> AddBookAsync(
        CreateBookRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var isbn = Isbn.Create(request.Isbn);

        var existing = await _bookRepository.GetByIsbnAsync(isbn, cancellationToken);
        if (existing is not null)
        {
            throw new DomainException($"Книга з ISBN '{isbn.Value}' вже існує в каталозі.");
        }

        var book = Book.Create(request.Title, request.Author, isbn, request.TotalCopies);
        var bookAddedEvent = new BookAddedEvent(book.Id, book.Title, book.Author, book.TotalCopies, _dateTimeProvider.UtcNow);

        await _bookRepository.AddAsync(book, cancellationToken);
        var outboxId = await _outboxWriter.EnqueueAsync(bookAddedEvent, cancellationToken);

        // Transactional Outbox: книга та подія зберігаються однією атомарною транзакцією
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _eventBus.PublishAsync(bookAddedEvent, cancellationToken);
        await _outboxWriter.MarkAsProcessedAsync(outboxId, cancellationToken);

        return _bookMapper.ToDetailsDto(book);
    }

    public async Task<BookDetailsDto> AddBookCopiesAsync(
        Guid bookId,
        AddBookCopiesRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var book = await _bookRepository.GetByIdAsync(bookId, cancellationToken)
            ?? throw new KeyNotFoundException($"Книгу з ID '{bookId}' не знайдено.");

        book.AddCopies(request.Count);
        await _bookRepository.UpdateAsync(book, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _bookMapper.ToDetailsDto(book);
    }
}
