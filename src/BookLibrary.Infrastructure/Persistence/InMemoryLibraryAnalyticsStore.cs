using System.Collections.Concurrent;
using BookLibrary.Application.Analytics;

namespace BookLibrary.Infrastructure.Persistence;

/// <summary>
/// In-memory сховище аналітичних метрик, що реалізує розділені інтерфейси ILibraryAnalyticsReader та ILibraryAnalyticsWriter (ISP).
/// </summary>
public sealed class InMemoryLibraryAnalyticsStore : ILibraryAnalyticsReader, ILibraryAnalyticsWriter
{
    private int _booksAddedCount;
    private int _totalLoansCreated;
    private int _totalBooksReturned;
    private int _overdueReturnsCount;
    private readonly ConcurrentDictionary<string, int> _borrowsByBookTitle = new();

    public Task RecordBookAddedAsync(CancellationToken cancellationToken = default)
    {
        Interlocked.Increment(ref _booksAddedCount);
        return Task.CompletedTask;
    }

    public Task RecordBookBorrowedAsync(string bookTitle, CancellationToken cancellationToken = default)
    {
        Interlocked.Increment(ref _totalLoansCreated);
        _borrowsByBookTitle.AddOrUpdate(bookTitle, 1, (_, current) => current + 1);
        return Task.CompletedTask;
    }

    public Task RecordBookReturnedAsync(bool wasOverdue, CancellationToken cancellationToken = default)
    {
        Interlocked.Increment(ref _totalBooksReturned);
        if (wasOverdue)
        {
            Interlocked.Increment(ref _overdueReturnsCount);
        }

        return Task.CompletedTask;
    }

    public Task<LibraryAnalyticsSnapshot> GetSnapshotAsync(CancellationToken cancellationToken = default)
    {
        var snapshot = new LibraryAnalyticsSnapshot(
            Volatile.Read(ref _booksAddedCount),
            Volatile.Read(ref _totalLoansCreated),
            Volatile.Read(ref _totalBooksReturned),
            Volatile.Read(ref _overdueReturnsCount),
            new Dictionary<string, int>(_borrowsByBookTitle));

        return Task.FromResult(snapshot);
    }
}
