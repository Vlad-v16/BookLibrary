namespace BookLibrary.Application.Catalog.Caching;

/// <summary>
/// Централізоване формування ключів кешу каталогу для узгодженої інвалідації.
/// </summary>
public static class CatalogCacheKeys
{
    public const string AllBooks = "catalog:books:all";

    public static string BookById(Guid id) => $"catalog:book:{id}";
}
