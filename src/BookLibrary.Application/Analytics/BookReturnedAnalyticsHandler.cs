using BookLibrary.Application.Events;
using BookLibrary.Domain.Lending.Events;

namespace BookLibrary.Application.Analytics;

/// <summary>
/// Споживач (Consumer) події BookReturnedEvent — оновлює статистику повернень і прострочень.
/// </summary>
public sealed class BookReturnedAnalyticsHandler : IEventHandler<BookReturnedEvent>
{
    private readonly ILibraryAnalyticsStore _analyticsStore;

    public BookReturnedAnalyticsHandler(ILibraryAnalyticsStore analyticsStore)
    {
        _analyticsStore = analyticsStore;
    }

    public Task HandleAsync(BookReturnedEvent @event, CancellationToken cancellationToken = default)
    {
        return _analyticsStore.RecordBookReturnedAsync(@event.WasOverdue, cancellationToken);
    }
}
