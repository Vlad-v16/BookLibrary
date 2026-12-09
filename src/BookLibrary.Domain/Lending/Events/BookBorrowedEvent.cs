using BookLibrary.Domain.Common;

namespace BookLibrary.Domain.Lending.Events;

/// <summary>
/// Подія, що фіксує факт видачі книги читачу.
/// </summary>
public sealed record BookBorrowedEvent(
    Guid LoanId,
    Guid BookId,
    string BookTitle,
    Guid MemberId,
    string MemberEmail,
    DateTime DueAtUtc,
    DateTime OccurredAtUtc) : IDomainEvent;
