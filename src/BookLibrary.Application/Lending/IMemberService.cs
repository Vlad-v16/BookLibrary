using BookLibrary.Application.Lending.Dtos;

namespace BookLibrary.Application.Lending;

/// <summary>
/// Абстракція сервісу управління читачами: взаємодіє з зовнішніми шарами виключно через DTO.
/// </summary>
public interface IMemberService
{
    Task<IReadOnlyList<MemberDto>> GetAllMembersAsync(CancellationToken cancellationToken = default);
    Task<MemberDto> RegisterMemberAsync(RegisterMemberRequestDto request, CancellationToken cancellationToken = default);
}
