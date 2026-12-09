using BookLibrary.Application.Events;
using BookLibrary.Domain.Catalog.Events;

namespace BookLibrary.Application.Analytics;

/// <summary>
/// Споживач (Consumer) події BookAddedEvent — залежить лише від ILibraryAnalyticsWriter (ISP).
/// </summary>
public sealed class BookAddedAnalyticsHandler : IEventHandler<BookAddedEvent>
{
    private readonly ILibraryAnalyticsWriter _analyticsWriter;

    public BookAddedAnalyticsHandler(ILibraryAnalyticsWriter analyticsWriter)
    {
        _analyticsWriter = analyticsWriter;
    }

    public Task HandleAsync(BookAddedEvent @event, CancellationToken cancellationToken = default)
    {
        return _analyticsWriter.RecordBookAddedAsync(cancellationToken);
    }
}
