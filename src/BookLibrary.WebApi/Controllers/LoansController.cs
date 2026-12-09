using BookLibrary.Application.Lending;
using Microsoft.AspNetCore.Mvc;

namespace BookLibrary.WebApi.Controllers;

/// <summary>
/// Тонкий контролер для видачі та повернення книг у Bounded Context "Lending".
/// </summary>
[ApiController]
[Route("api/loans")]
public sealed class LoansController : ControllerBase
{
    private readonly LendingService _lendingService;

    public LoansController(LendingService lendingService)
    {
        _lendingService = lendingService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<LoanSummary>>> GetAll(CancellationToken cancellationToken)
    {
        var loans = await _lendingService.GetAllLoansAsync(cancellationToken);
        return Ok(loans);
    }

    [HttpPost]
    public async Task<ActionResult<LoanSummary>> Borrow(
        [FromBody] BorrowBookCommand command,
        CancellationToken cancellationToken)
    {
        var loan = await _lendingService.BorrowBookAsync(command, cancellationToken);
        return Created($"/api/loans/{loan.Id}", loan);
    }

    [HttpPost("{id:guid}/return")]
    public async Task<ActionResult<LoanSummary>> Return(Guid id, CancellationToken cancellationToken)
    {
        var loan = await _lendingService.ReturnBookAsync(id, cancellationToken);
        return Ok(loan);
    }
}
