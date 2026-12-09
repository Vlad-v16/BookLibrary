using BookLibrary.Application.Lending;
using Microsoft.AspNetCore.Mvc;

namespace BookLibrary.WebApi.Controllers;

/// <summary>
/// Тонкий контролер для керування читачами у Bounded Context "Lending".
/// </summary>
[ApiController]
[Route("api/members")]
public sealed class MembersController : ControllerBase
{
    private readonly LendingService _lendingService;

    public MembersController(LendingService lendingService)
    {
        _lendingService = lendingService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MemberSummary>>> GetAll(CancellationToken cancellationToken)
    {
        var members = await _lendingService.GetAllMembersAsync(cancellationToken);
        return Ok(members);
    }

    [HttpPost]
    public async Task<ActionResult<MemberSummary>> Register(
        [FromBody] RegisterMemberCommand command,
        CancellationToken cancellationToken)
    {
        var member = await _lendingService.RegisterMemberAsync(command, cancellationToken);
        return Created($"/api/members/{member.Id}", member);
    }
}
