using BookLibrary.Application.Caching;
using BookLibrary.Application.Events;
using BookLibrary.Domain.Lending.Events;

namespace BookLibrary.Application.Catalog.Caching;

/// <summary>
/// Подієвий інвалідатор кешу каталогу: при видачі або поверненні книги в контексті Lending
/// автоматично очищає кешовані записи каталогу, підтримуючи узгодженість без жорсткої зв'язаності.
/// </summary>
public sealed class CatalogCacheInvalidationHandler :
    IEventHandler<BookBorrowedEvent>,
    IEventHandler<BookReturnedEvent>
{
    private readonly ICacheService _cache;

    public CatalogCacheInvalidationHandler(ICacheService cache)
    {
        _cache = cache;
    }

    public async Task HandleAsync(BookBorrowedEvent @event, CancellationToken cancellationToken = default)
    {
        await _cache.RemoveAsync(CatalogCacheKeys.BookById(@event.BookId), cancellationToken);
        await _cache.RemoveAsync(CatalogCacheKeys.AllBooks, cancellationToken);
    }

    public async Task HandleAsync(BookReturnedEvent @event, CancellationToken cancellationToken = default)
    {
        await _cache.RemoveAsync(CatalogCacheKeys.BookById(@event.BookId), cancellationToken);
        await _cache.RemoveAsync(CatalogCacheKeys.AllBooks, cancellationToken);
    }
}
