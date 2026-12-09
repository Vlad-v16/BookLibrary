namespace BookLibrary.Domain.Lending.Policies;

/// <summary>
/// Студентська політика видачі книг (до 5 книг, до 21 дня, пільговий штраф 2 грн/день).
/// </summary>
public sealed class StudentLoanPolicy : ILoanPolicy
{
    public MemberType ApplicableTo => MemberType.Student;
    public int MaxActiveLoans => 5;
    public int MaxLoanDays => 21;
    public decimal DailyOverdueFine => 2.00m;

    public decimal CalculateOverdueFine(int overdueDays) =>
        overdueDays <= 0 ? 0m : overdueDays * DailyOverdueFine;
}
