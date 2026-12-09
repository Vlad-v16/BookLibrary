using BookLibrary.Application.Lending.Dtos;

namespace BookLibrary.Application.Lending;

/// <summary>
/// Абстракція сервісу видачі та повернення книг: працює виключно з операційними DTO.
/// </summary>
public interface ILoanService
{
    Task<IReadOnlyList<LoanListItemDto>> GetAllLoansAsync(CancellationToken cancellationToken = default);
    Task<LoanDetailsDto> BorrowBookAsync(BorrowBookRequestDto request, CancellationToken cancellationToken = default);
    Task<LoanDetailsDto> ReturnBookAsync(Guid loanId, CancellationToken cancellationToken = default);
}
