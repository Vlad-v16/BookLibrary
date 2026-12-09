namespace BookLibrary.Application.Lending;

/// <summary>
/// Абстракція сервісу управління читачами (SRP + DIP: відокремлено від логіки видачі книг).
/// </summary>
public interface IMemberService
{
    Task<IReadOnlyList<MemberSummary>> GetAllMembersAsync(CancellationToken cancellationToken = default);
    Task<MemberSummary> RegisterMemberAsync(RegisterMemberCommand command, CancellationToken cancellationToken = default);
}
