using BookLibrary.Domain.Common;
using BookLibrary.Domain.Lending;
using BookLibrary.Domain.Lending.Policies;

namespace BookLibrary.Application.Lending;

/// <summary>
/// Абстракція вибору політики видачі книг за категорією читача (OCP + DIP).
/// </summary>
public interface ILoanPolicyResolver
{
    ILoanPolicy Resolve(MemberType memberType);
}

/// <summary>
/// Резолвер політик без умовних конструкцій if/switch: нові категорії додаються реєстрацією нового ILoanPolicy (OCP).
/// </summary>
public sealed class LoanPolicyResolver : ILoanPolicyResolver
{
    private readonly IReadOnlyDictionary<MemberType, ILoanPolicy> _policies;

    public LoanPolicyResolver(IEnumerable<ILoanPolicy> policies)
    {
        _policies = policies.ToDictionary(p => p.ApplicableTo);
    }

    public ILoanPolicy Resolve(MemberType memberType)
    {
        if (_policies.TryGetValue(memberType, out var policy))
        {
            return policy;
        }

        throw new DomainException($"Політику видачі для категорії читача '{memberType}' не налаштовано.");
    }
}
