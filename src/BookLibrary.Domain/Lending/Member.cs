using BookLibrary.Domain.Common;

namespace BookLibrary.Domain.Lending;

/// <summary>
/// Корінь агрегату Member у Bounded Context "Lending".
/// Відповідає за обліковий запис читача та його ліміт одночасно взятих книг.
/// </summary>
public sealed class Member : AggregateRoot
{
    public const int DefaultMaxActiveLoans = 3;

    public string FullName { get; private set; }
    public Email Email { get; private set; }
    public MemberType MemberType { get; private set; }
    public int MaxActiveLoans { get; private set; }

    private Member()
    {
        FullName = string.Empty;
        Email = null!;
    }

    private Member(Guid id, string fullName, Email email, MemberType memberType, int maxActiveLoans)
        : base(id)
    {
        FullName = fullName;
        Email = email;
        MemberType = memberType;
        MaxActiveLoans = maxActiveLoans;
    }

    public static Member Register(
        string fullName,
        Email email,
        MemberType memberType = MemberType.Standard,
        int maxActiveLoans = DefaultMaxActiveLoans)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new DomainException("Ім'я читача є обов'язковим.");
        }

        if (email is null)
        {
            throw new DomainException("Email читача є обов'язковим.");
        }

        if (maxActiveLoans < 1)
        {
            throw new DomainException("Максимальна кількість активних видач має бути щонайменше 1.");
        }

        return new Member(Guid.NewGuid(), fullName.Trim(), email, memberType, maxActiveLoans);
    }

    public bool CanBorrow(int currentActiveLoansCount) => currentActiveLoansCount < MaxActiveLoans;
}
