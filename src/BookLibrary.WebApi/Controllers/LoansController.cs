using BookLibrary.Application.Lending;
using Microsoft.AspNetCore.Mvc;

namespace BookLibrary.WebApi.Controllers;

/// <summary>
/// Тонкий контролер для видачі та повернення книг (залежить від абстракції ILoanService — DIP/SRP).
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
    public async Task<ActionResult<IReadOnlyList<LoanSummary>>> GetAll(CancellationToken cancellationToken)
    {
        var loans = await _loanService.GetAllLoansAsync(cancellationToken);
        return Ok(loans);
    }

    [HttpPost]
    public async Task<ActionResult<LoanSummary>> Borrow(
        [FromBody] BorrowBookCommand command,
        CancellationToken cancellationToken)
    {
        var loan = await _loanService.BorrowBookAsync(command, cancellationToken);
        return Created($"/api/loans/{loan.Id}", loan);
    }

    [HttpPost("{id:guid}/return")]
    public async Task<ActionResult<LoanSummary>> Return(Guid id, CancellationToken cancellationToken)
    {
        var loan = await _loanService.ReturnBookAsync(id, cancellationToken);
        return Ok(loan);
    }
}
