using BookLibrary.Application.Lending.Dtos;
using BookLibrary.Domain.Lending;

namespace BookLibrary.Application.Lending.Mapping;

/// <summary>
/// Спеціалізований мапер між доменною сутністю Member та MemberDto.
/// </summary>
public interface IMemberMapper
{
    MemberDto ToDto(Member member);
}

public sealed class MemberMapper : IMemberMapper
{
    public MemberDto ToDto(Member member) => new(
        member.Id,
        member.FullName,
        member.Email.Value,
        member.MemberType.ToString(),
        member.MaxActiveLoans);
}
