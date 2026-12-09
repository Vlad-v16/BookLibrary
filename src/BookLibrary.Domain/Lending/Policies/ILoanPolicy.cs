namespace BookLibrary.Domain.Lending.Policies;

/// <summary>
/// Політика видачі книг для певної категорії читачів (Open/Closed Principle).
/// Усі реалізації зобов'язані дотримуватись єдиного контракту без винятків на кшталт NotSupportedException (Liskov Substitution Principle).
/// </summary>
public interface ILoanPolicy
{
    MemberType ApplicableTo { get; }
    int MaxActiveLoans { get; }
    int MaxLoanDays { get; }
    decimal DailyOverdueFine { get; }

    /// <summary>
    /// Обчислює штраф за прострочення. Для overdueDays &lt;= 0 завжди повертає 0.
    /// </summary>
    decimal CalculateOverdueFine(int overdueDays);
}
