using BookLibrary.Application.Common;
using BookLibrary.Application.Lending.Dtos;
using BookLibrary.Application.Lending.Mapping;
using BookLibrary.Domain.Common;
using BookLibrary.Domain.Lending;

namespace BookLibrary.Application.Lending;

/// <summary>
/// Сервіс прикладного рівня з єдиною відповідальністю (SRP) — реєстрація та облік читачів.
/// Делегує перетворення Member у MemberDto спеціалізованому IMemberMapper.
/// </summary>
public sealed class MemberService : IMemberService
{
    private readonly IMemberRepository _memberRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILoanPolicyResolver _policyResolver;
    private readonly IMemberMapper _memberMapper;

    public MemberService(
        IMemberRepository memberRepository,
        IUnitOfWork unitOfWork,
        ILoanPolicyResolver policyResolver,
        IMemberMapper memberMapper)
    {
        _memberRepository = memberRepository;
        _unitOfWork = unitOfWork;
        _policyResolver = policyResolver;
        _memberMapper = memberMapper;
    }

    public async Task<IReadOnlyList<MemberDto>> GetAllMembersAsync(CancellationToken cancellationToken = default)
    {
        var members = await _memberRepository.GetAllAsync(cancellationToken);
        return members.Select(_memberMapper.ToDto).ToList();
    }

    public async Task<MemberDto> RegisterMemberAsync(
        RegisterMemberRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var email = Email.Create(request.Email);

        var existing = await _memberRepository.GetByEmailAsync(email, cancellationToken);
        if (existing is not null)
        {
            throw new DomainException($"Читач з email '{email.Value}' вже зареєстрований.");
        }

        if (!Enum.TryParse<MemberType>(request.MemberType, ignoreCase: true, out var memberType))
        {
            throw new DomainException(
                $"Невідома категорія читача: '{request.MemberType}'. Доступні: Standard, Student, Researcher.");
        }

        var policy = _policyResolver.Resolve(memberType);
        var member = Member.Register(request.FullName, email, memberType, policy.MaxActiveLoans);
        await _memberRepository.AddAsync(member, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _memberMapper.ToDto(member);
    }
}
