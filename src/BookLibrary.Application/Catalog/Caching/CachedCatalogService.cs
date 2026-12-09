using BookLibrary.Application.Caching;
using BookLibrary.Application.Catalog.Dtos;

namespace BookLibrary.Application.Catalog.Caching;

/// <summary>
/// Декоратор над ICatalogService (патерн Decorator + Cache-Aside):
/// відокремлює логіку кешування від бізнес-логіки CatalogService.
/// Кешує операції читання з обмеженим TTL та інвалідує кеш після мутацій.
/// </summary>
public sealed class CachedCatalogService : ICatalogService
{
    private static readonly TimeSpan DefaultTtl = TimeSpan.FromSeconds(60);

    private readonly ICatalogService _inner;
    private readonly ICacheService _cache;

    public CachedCatalogService(ICatalogService inner, ICacheService cache)
    {
        _inner = inner;
        _cache = cache;
    }

    public async Task<IReadOnlyList<BookListItemDto>> GetAllBooksAsync(CancellationToken cancellationToken = default)
    {
        var cached = await _cache.GetAsync<List<BookListItemDto>>(CatalogCacheKeys.AllBooks, cancellationToken);
        if (cached is not null)
        {
            return cached;
        }

        var books = await _inner.GetAllBooksAsync(cancellationToken);
        await _cache.SetAsync(CatalogCacheKeys.AllBooks, books, DefaultTtl, cancellationToken);
        return books;
    }

    public async Task<BookDetailsDto?> GetBookByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var cacheKey = CatalogCacheKeys.BookById(id);
        var cached = await _cache.GetAsync<BookDetailsDto>(cacheKey, cancellationToken);
        if (cached is not null)
        {
            return cached;
        }

        var book = await _inner.GetBookByIdAsync(id, cancellationToken);
        if (book is not null)
        {
            await _cache.SetAsync(cacheKey, book, DefaultTtl, cancellationToken);
        }

        return book;
    }

    public async Task<BookDetailsDto> AddBookAsync(
        CreateBookRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var created = await _inner.AddBookAsync(request, cancellationToken);

        // Явна інвалідація списку книг після додавання нової книги
        await _cache.RemoveAsync(CatalogCacheKeys.AllBooks, cancellationToken);
        return created;
    }

    public async Task<BookDetailsDto> AddBookCopiesAsync(
        Guid bookId,
        AddBookCopiesRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var updated = await _inner.AddBookCopiesAsync(bookId, request, cancellationToken);

        // Явна інвалідація картки книги та списку каталогу після зміни кількості примірників
        await _cache.RemoveAsync(CatalogCacheKeys.BookById(bookId), cancellationToken);
        await _cache.RemoveAsync(CatalogCacheKeys.AllBooks, cancellationToken);
        return updated;
    }
}
