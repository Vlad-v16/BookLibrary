using BookLibrary.Application.Lending.Dtos;
using BookLibrary.Domain.Lending;
using BookLibrary.Domain.Lending.Policies;

namespace BookLibrary.Application.Lending.Mapping;

/// <summary>
/// Спеціалізований мапер між доменною сутністю Loan та окремими DTO для списку і деталей.
/// </summary>
public interface ILoanMapper
{
    LoanListItemDto ToListItemDto(Loan loan, DateTime currentUtc, ILoanPolicy policy);
    LoanDetailsDto ToDetailsDto(Loan loan, DateTime currentUtc, ILoanPolicy policy);
}

public sealed class LoanMapper : ILoanMapper
{
    public LoanListItemDto ToListItemDto(Loan loan, DateTime currentUtc, ILoanPolicy policy)
    {
        var overdueFine = policy.CalculateOverdueFine(loan.GetOverdueDays(currentUtc));

        return new LoanListItemDto(
            loan.Id,
            loan.BookTitle,
            loan.MemberId,
            loan.Period.DueAtUtc,
            loan.Status.ToString(),
            loan.IsOverdue(currentUtc),
            overdueFine);
    }

    public LoanDetailsDto ToDetailsDto(Loan loan, DateTime currentUtc, ILoanPolicy policy)
    {
        var overdueFine = policy.CalculateOverdueFine(loan.GetOverdueDays(currentUtc));

        return new LoanDetailsDto(
            loan.Id,
            loan.BookId,
            loan.BookTitle,
            loan.MemberId,
            loan.Period.BorrowedAtUtc,
            loan.Period.DueAtUtc,
            loan.Status.ToString(),
            loan.ReturnedAtUtc,
            loan.IsOverdue(currentUtc),
            overdueFine);
    }
}
