namespace BookLibrary.Domain.Lending;

/// <summary>
/// Категорія читача бібліотеки, що визначає застосовну політику видачі книг (OCP/LSP).
/// </summary>
public enum MemberType
{
    Standard = 1,
    Student = 2,
    Researcher = 3
}
