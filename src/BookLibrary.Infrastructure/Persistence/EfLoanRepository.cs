using BookLibrary.Application.Lending;
using BookLibrary.Domain.Lending;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary.Infrastructure.Persistence;

/// <summary>
/// EF Core реалізація репозиторію видач книг.
/// Не викликає SaveChangesAsync — фіксацією транзакції керує IUnitOfWork.
/// </summary>
public sealed class EfLoanRepository : ILoanRepository
{
    private readonly BookLibraryDbContext _dbContext;

    public EfLoanRepository(BookLibraryDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Loan>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Loans
            .AsNoTracking()
            .OrderByDescending(l => l.Period.BorrowedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public Task<Loan?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _dbContext.Loans.FirstOrDefaultAsync(l => l.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Loan>> GetActiveByMemberIdAsync(Guid memberId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Loans
            .AsNoTracking()
            .Where(l => l.MemberId == memberId && l.Status == LoanStatus.Active)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Loan loan, CancellationToken cancellationToken = default)
    {
        await _dbContext.Loans.AddAsync(loan, cancellationToken);
    }

    public Task UpdateAsync(Loan loan, CancellationToken cancellationToken = default)
    {
        if (_dbContext.Entry(loan).State == EntityState.Detached)
        {
            _dbContext.Loans.Update(loan);
        }

        return Task.CompletedTask;
    }
}
