namespace BookLibrary.Application.Analytics;

public sealed record LibraryAnalyticsSnapshot(
    int BooksAddedCount,
    int TotalLoansCreated,
    int TotalBooksReturned,
    int OverdueReturnsCount,
    IReadOnlyDictionary<string, int> BorrowsByBookTitle);

/// <summary>
/// Абстракція сховища аналітики бібліотеки, що оновлюється виключно через події системи.
/// </summary>
public interface ILibraryAnalyticsStore
{
    Task RecordBookAddedAsync(CancellationToken cancellationToken = default);
    Task RecordBookBorrowedAsync(string bookTitle, CancellationToken cancellationToken = default);
    Task RecordBookReturnedAsync(bool wasOverdue, CancellationToken cancellationToken = default);
    Task<LibraryAnalyticsSnapshot> GetSnapshotAsync(CancellationToken cancellationToken = default);
}
