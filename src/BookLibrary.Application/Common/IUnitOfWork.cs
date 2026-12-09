namespace BookLibrary.Application.Common;

/// <summary>
/// Шаблон Unit of Work: координує атомарне збереження змін з усіх репозиторіїв у межах однієї транзакції.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
