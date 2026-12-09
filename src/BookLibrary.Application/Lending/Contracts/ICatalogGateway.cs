namespace BookLibrary.Application.Lending.Contracts;

/// <summary>
/// Контракт даних, який контекст Lending отримує від контексту Catalog.
/// </summary>
public sealed record CatalogBookInfo(Guid BookId, string Title, bool IsAvailable);

/// <summary>
/// Чітко визначений контракт взаємодії між Bounded Context "Lending" та Bounded Context "Catalog".
/// Контекст Lending не звертається напряму до репозиторіїв або сутностей Catalog.
/// </summary>
public interface ICatalogGateway
{
    Task<CatalogBookInfo?> GetBookInfoAsync(Guid bookId, CancellationToken cancellationToken = default);
    Task ReserveBookCopyAsync(Guid bookId, CancellationToken cancellationToken = default);
    Task ReleaseBookCopyAsync(Guid bookId, CancellationToken cancellationToken = default);
}
