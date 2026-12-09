namespace BookLibrary.Application.Lending;

/// <summary>
/// Абстракція сервісу видачі та повернення книг (SRP + DIP: відокремлено від управління читачами).
/// </summary>
public interface ILoanService
{
    Task<IReadOnlyList<LoanSummary>> GetAllLoansAsync(CancellationToken cancellationToken = default);
    Task<LoanSummary> BorrowBookAsync(BorrowBookCommand command, CancellationToken cancellationToken = default);
    Task<LoanSummary> ReturnBookAsync(Guid loanId, CancellationToken cancellationToken = default);
}
