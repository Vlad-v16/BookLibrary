using BookLibrary.Application.Lending;
using BookLibrary.Application.Lending.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace BookLibrary.WebApi.Controllers;

/// <summary>
/// Тонкий контролер для видачі та повернення книг — працює виключно з DTO (LoanListItemDto, LoanDetailsDto, BorrowBookRequestDto).
/// </summary>
[ApiController]
[Route("api/loans")]
public sealed class LoansController : ControllerBase
{
    private readonly ILoanService _loanService;

    public LoansController(ILoanService loanService)
    {
        _loanService = loanService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<LoanListItemDto>>> GetAll(CancellationToken cancellationToken)
    {
        var loans = await _loanService.GetAllLoansAsync(cancellationToken);
        return Ok(loans);
    }

    [HttpPost]
    public async Task<ActionResult<LoanDetailsDto>> Borrow(
        [FromBody] BorrowBookRequestDto request,
        CancellationToken cancellationToken)
    {
        var loan = await _loanService.BorrowBookAsync(request, cancellationToken);
        return Created($"/api/loans/{loan.Id}", loan);
    }

    [HttpPost("{id:guid}/return")]
    public async Task<ActionResult<LoanDetailsDto>> Return(Guid id, CancellationToken cancellationToken)
    {
        var loan = await _loanService.ReturnBookAsync(id, cancellationToken);
        return Ok(loan);
    }
}
