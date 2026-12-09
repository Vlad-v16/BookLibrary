using BookLibrary.Domain.Common;

namespace BookLibrary.Domain.Lending;

/// <summary>
/// Value Object, що інкапсулює термін видачі книги та бізнес-правила щодо його тривалості.
/// </summary>
public sealed class LoanPeriod : ValueObject
{
    public const int MinDays = 1;
    public const int MaxDays = 30;

    public DateTime BorrowedAtUtc { get; private set; }
    public DateTime DueAtUtc { get; private set; }
    public int DurationDays => (DueAtUtc - BorrowedAtUtc).Days;

    private LoanPeriod()
    {
    }

    private LoanPeriod(DateTime borrowedAtUtc, DateTime dueAtUtc)
    {
        BorrowedAtUtc = borrowedAtUtc;
        DueAtUtc = dueAtUtc;
    }

    public static LoanPeriod Create(DateTime borrowedAtUtc, int durationDays)
    {
        if (durationDays < MinDays || durationDays > MaxDays)
        {
            throw new DomainException($"Термін видачі книги має бути від {MinDays} до {MaxDays} днів.");
        }

        var normalizedStart = DateTime.SpecifyKind(borrowedAtUtc, DateTimeKind.Utc);
        return new LoanPeriod(normalizedStart, normalizedStart.AddDays(durationDays));
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return BorrowedAtUtc;
        yield return DueAtUtc;
    }
}
