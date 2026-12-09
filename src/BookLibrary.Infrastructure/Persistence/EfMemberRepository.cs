using BookLibrary.Application.Lending;
using BookLibrary.Domain.Lending;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary.Infrastructure.Persistence;

/// <summary>
/// EF Core реалізація репозиторію читачів.
/// Не викликає SaveChangesAsync — фіксацією транзакції керує IUnitOfWork.
/// </summary>
public sealed class EfMemberRepository : IMemberRepository
{
    private readonly BookLibraryDbContext _dbContext;

    public EfMemberRepository(BookLibraryDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Member>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Members
            .AsNoTracking()
            .OrderBy(m => m.FullName)
            .ToListAsync(cancellationToken);
    }

    public Task<Member?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _dbContext.Members.FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
    }

    public Task<Member?> GetByEmailAsync(Email email, CancellationToken cancellationToken = default)
    {
        return _dbContext.Members.FirstOrDefaultAsync(m => m.Email == email, cancellationToken);
    }

    public async Task AddAsync(Member member, CancellationToken cancellationToken = default)
    {
        await _dbContext.Members.AddAsync(member, cancellationToken);
    }
}
