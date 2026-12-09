namespace BookLibrary.Domain.Lending.Policies;

/// <summary>
/// Стандартна політика видачі книг (до 3 книг, до 14 днів, штраф 5 грн/день).
/// </summary>
public sealed class StandardLoanPolicy : ILoanPolicy
{
    public MemberType ApplicableTo => MemberType.Standard;
    public int MaxActiveLoans => 3;
    public int MaxLoanDays => 14;
    public decimal DailyOverdueFine => 5.00m;

    public decimal CalculateOverdueFine(int overdueDays) =>
        overdueDays <= 0 ? 0m : overdueDays * DailyOverdueFine;
}
