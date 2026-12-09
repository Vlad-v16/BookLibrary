namespace BookLibrary.Application.Analytics;

/// <summary>
/// Вузькоспеціалізований інтерфейс лише для запису аналітичних подій (Interface Segregation Principle).
/// </summary>
public interface ILibraryAnalyticsWriter
{
    Task RecordBookAddedAsync(CancellationToken cancellationToken = default);
    Task RecordBookBorrowedAsync(string bookTitle, CancellationToken cancellationToken = default);
    Task RecordBookReturnedAsync(bool wasOverdue, CancellationToken cancellationToken = default);
}
