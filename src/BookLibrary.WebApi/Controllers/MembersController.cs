using BookLibrary.Application.Lending;
using Microsoft.AspNetCore.Mvc;

namespace BookLibrary.WebApi.Controllers;

/// <summary>
/// Тонкий контролер для керування читачами (залежить від абстракції IMemberService — DIP/SRP).
/// </summary>
[ApiController]
[Route("api/members")]
public sealed class MembersController : ControllerBase
{
    private readonly IMemberService _memberService;

    public MembersController(IMemberService memberService)
    {
        _memberService = memberService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MemberSummary>>> GetAll(CancellationToken cancellationToken)
    {
        var members = await _memberService.GetAllMembersAsync(cancellationToken);
        return Ok(members);
    }

    [HttpPost]
    public async Task<ActionResult<MemberSummary>> Register(
        [FromBody] RegisterMemberCommand command,
        CancellationToken cancellationToken)
    {
        var member = await _memberService.RegisterMemberAsync(command, cancellationToken);
        return Created($"/api/members/{member.Id}", member);
    }
}
