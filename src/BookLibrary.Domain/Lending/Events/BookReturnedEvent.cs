using BookLibrary.Domain.Common;

namespace BookLibrary.Domain.Lending.Events;

/// <summary>
/// Подія, що фіксує факт повернення книги читачем.
/// </summary>
public sealed record BookReturnedEvent(
    Guid LoanId,
    Guid BookId,
    string BookTitle,
    Guid MemberId,
    DateTime ReturnedAtUtc,
    bool WasOverdue,
    DateTime OccurredAtUtc) : IDomainEvent;
