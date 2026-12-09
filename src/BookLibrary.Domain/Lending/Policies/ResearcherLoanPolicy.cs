namespace BookLibrary.Domain.Lending.Policies;

/// <summary>
/// Політика для науковців (до 10 книг, до 30 днів, без штрафу — коректно повертає 0m відповідно до LSP).
/// </summary>
public sealed class ResearcherLoanPolicy : ILoanPolicy
{
    public MemberType ApplicableTo => MemberType.Researcher;
    public int MaxActiveLoans => 10;
    public int MaxLoanDays => 30;
    public decimal DailyOverdueFine => 0m;

    public decimal CalculateOverdueFine(int overdueDays) => 0m;
}
