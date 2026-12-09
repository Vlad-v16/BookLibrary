using BookLibrary.Application.Events;
using BookLibrary.Domain.Lending.Events;

namespace BookLibrary.Application.Analytics;

/// <summary>
/// Споживач (Consumer) події BookReturnedEvent — залежить лише від ILibraryAnalyticsWriter (ISP).
/// </summary>
public sealed class BookReturnedAnalyticsHandler : IEventHandler<BookReturnedEvent>
{
    private readonly ILibraryAnalyticsWriter _analyticsWriter;

    public BookReturnedAnalyticsHandler(ILibraryAnalyticsWriter analyticsWriter)
    {
        _analyticsWriter = analyticsWriter;
    }

    public Task HandleAsync(BookReturnedEvent @event, CancellationToken cancellationToken = default)
    {
        return _analyticsWriter.RecordBookReturnedAsync(@event.WasOverdue, cancellationToken);
    }
}
