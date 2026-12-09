using BookLibrary.Application.Events;
using BookLibrary.Domain.Catalog.Events;

namespace BookLibrary.Application.Analytics;

/// <summary>
/// Споживач (Consumer) події BookAddedEvent — оновлює лічильник доданих книг в аналітиці.
/// </summary>
public sealed class BookAddedAnalyticsHandler : IEventHandler<BookAddedEvent>
{
    private readonly ILibraryAnalyticsStore _analyticsStore;

    public BookAddedAnalyticsHandler(ILibraryAnalyticsStore analyticsStore)
    {
        _analyticsStore = analyticsStore;
    }

    public Task HandleAsync(BookAddedEvent @event, CancellationToken cancellationToken = default)
    {
        return _analyticsStore.RecordBookAddedAsync(cancellationToken);
    }
}
