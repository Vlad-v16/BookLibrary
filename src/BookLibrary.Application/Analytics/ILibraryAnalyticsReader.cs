namespace BookLibrary.Application.Analytics;

public sealed record LibraryAnalyticsSnapshot(
    int BooksAddedCount,
    int TotalLoansCreated,
    int TotalBooksReturned,
    int OverdueReturnsCount,
    IReadOnlyDictionary<string, int> BorrowsByBookTitle);

/// <summary>
/// Вузькоспеціалізований інтерфейс лише для читання аналітики (Interface Segregation Principle).
/// </summary>
public interface ILibraryAnalyticsReader
{
    Task<LibraryAnalyticsSnapshot> GetSnapshotAsync(CancellationToken cancellationToken = default);
}
