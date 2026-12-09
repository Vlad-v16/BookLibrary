using BookLibrary.Application.Common;
using BookLibrary.Domain.Common;
using BookLibrary.Domain.Lending;

namespace BookLibrary.Application.Lending;

/// <summary>
/// Сервіс прикладного рівня з єдиною відповідальністю (SRP) — реєстрація та облік читачів.
/// Використовує ILoanPolicyResolver для визначення ліміту книг за категорією читача (OCP/DIP).
/// </summary>
public sealed class MemberService : IMemberService
{
    private readonly IMemberRepository _memberRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILoanPolicyResolver _policyResolver;

    public MemberService(
        IMemberRepository memberRepository,
        IUnitOfWork unitOfWork,
        ILoanPolicyResolver policyResolver)
    {
        _memberRepository = memberRepository;
        _unitOfWork = unitOfWork;
        _policyResolver = policyResolver;
    }

    public async Task<IReadOnlyList<MemberSummary>> GetAllMembersAsync(CancellationToken cancellationToken = default)
    {
        var members = await _memberRepository.GetAllAsync(cancellationToken);
        return members.Select(ToMemberSummary).ToList();
    }

    public async Task<MemberSummary> RegisterMemberAsync(
        RegisterMemberCommand command,
        CancellationToken cancellationToken = default)
    {
        var email = Email.Create(command.Email);

        var existing = await _memberRepository.GetByEmailAsync(email, cancellationToken);
        if (existing is not null)
        {
            throw new DomainException($"Читач з email '{email.Value}' вже зареєстрований.");
        }

        if (!Enum.TryParse<MemberType>(command.MemberType, ignoreCase: true, out var memberType))
        {
            throw new DomainException(
                $"Невідома категорія читача: '{command.MemberType}'. Доступні: Standard, Student, Researcher.");
        }

        var policy = _policyResolver.Resolve(memberType);
        var member = Member.Register(command.FullName, email, memberType, policy.MaxActiveLoans);
        await _memberRepository.AddAsync(member, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ToMemberSummary(member);
    }

    private static MemberSummary ToMemberSummary(Member member) => new(
        member.Id,
        member.FullName,
        member.Email.Value,
        member.MemberType.ToString(),
        member.MaxActiveLoans);
}
