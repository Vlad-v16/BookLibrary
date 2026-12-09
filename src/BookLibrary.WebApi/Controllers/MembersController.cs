using BookLibrary.Application.Lending;
using BookLibrary.Application.Lending.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace BookLibrary.WebApi.Controllers;

/// <summary>
/// Тонкий контролер для керування читачами — працює виключно з DTO (MemberDto, RegisterMemberRequestDto).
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
    public async Task<ActionResult<IReadOnlyList<MemberDto>>> GetAll(CancellationToken cancellationToken)
    {
        var members = await _memberService.GetAllMembersAsync(cancellationToken);
        return Ok(members);
    }

    [HttpPost]
    public async Task<ActionResult<MemberDto>> Register(
        [FromBody] RegisterMemberRequestDto request,
        CancellationToken cancellationToken)
    {
        var member = await _memberService.RegisterMemberAsync(request, cancellationToken);
        return Created($"/api/members/{member.Id}", member);
    }
}
