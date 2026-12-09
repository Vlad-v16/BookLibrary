using BookLibrary.Application.Events;
using BookLibrary.Domain.Lending.Events;

namespace BookLibrary.Application.Analytics;

/// <summary>
/// Споживач (Consumer) події BookBorrowedEvent — обліковує статистику видач і популярності книг.
/// </summary>
public sealed class BookBorrowedAnalyticsHandler : IEventHandler<BookBorrowedEvent>
{
    private readonly ILibraryAnalyticsStore _analyticsStore;

    public BookBorrowedAnalyticsHandler(ILibraryAnalyticsStore analyticsStore)
    {
        _analyticsStore = analyticsStore;
    }

    public Task HandleAsync(BookBorrowedEvent @event, CancellationToken cancellationToken = default)
    {
        return _analyticsStore.RecordBookBorrowedAsync(@event.BookTitle, cancellationToken);
    }
}
