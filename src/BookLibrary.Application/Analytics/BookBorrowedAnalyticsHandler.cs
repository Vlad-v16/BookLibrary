using BookLibrary.Application.Events;
using BookLibrary.Domain.Lending.Events;

namespace BookLibrary.Application.Analytics;

/// <summary>
/// Споживач (Consumer) події BookBorrowedEvent — залежить лише від ILibraryAnalyticsWriter (ISP).
/// </summary>
public sealed class BookBorrowedAnalyticsHandler : IEventHandler<BookBorrowedEvent>
{
    private readonly ILibraryAnalyticsWriter _analyticsWriter;

    public BookBorrowedAnalyticsHandler(ILibraryAnalyticsWriter analyticsWriter)
    {
        _analyticsWriter = analyticsWriter;
    }

    public Task HandleAsync(BookBorrowedEvent @event, CancellationToken cancellationToken = default)
    {
        return _analyticsWriter.RecordBookBorrowedAsync(@event.BookTitle, cancellationToken);
    }
}
