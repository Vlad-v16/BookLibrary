using System.Collections.Concurrent;
using BookLibrary.Application.Lending;
using BookLibrary.Domain.Lending;

namespace BookLibrary.Infrastructure.Persistence;

/// <summary>
/// In-memory реалізація репозиторію видач книг.
/// </summary>
public sealed class InMemoryLoanRepository : ILoanRepository
{
    private readonly ConcurrentDictionary<Guid, Loan> _loans = new();

    public Task<IReadOnlyList<Loan>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Loan> result = _loans.Values
            .OrderByDescending(l => l.Period.BorrowedAtUtc)
            .ToList();
        return Task.FromResult(result);
    }

    public Task<Loan?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _loans.TryGetValue(id, out var loan);
        return Task.FromResult(loan);
    }

    public Task<IReadOnlyList<Loan>> GetActiveByMemberIdAsync(Guid memberId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Loan> result = _loans.Values
            .Where(l => l.MemberId == memberId && l.Status == LoanStatus.Active)
            .ToList();
        return Task.FromResult(result);
    }

    public Task AddAsync(Loan loan, CancellationToken cancellationToken = default)
    {
        _loans[loan.Id] = loan;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Loan loan, CancellationToken cancellationToken = default)
    {
        _loans[loan.Id] = loan;
        return Task.CompletedTask;
    }
}
