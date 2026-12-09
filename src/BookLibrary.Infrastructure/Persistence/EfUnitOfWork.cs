using BookLibrary.Application.Common;

namespace BookLibrary.Infrastructure.Persistence;

/// <summary>
/// Реалізація Unit of Work на базі EF Core DbContext.
/// Усі зміни, підготовлені репозиторіями в межах запиту, фіксуються в БД однією атомарною транзакцією.
/// </summary>
public sealed class EfUnitOfWork : IUnitOfWork
{
    private readonly BookLibraryDbContext _dbContext;

    public EfUnitOfWork(BookLibraryDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}
