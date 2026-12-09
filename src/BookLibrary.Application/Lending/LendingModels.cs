namespace BookLibrary.Application.Lending;

public sealed record RegisterMemberCommand(
    string FullName,
    string Email,
    string MemberType = "Standard");

public sealed record BorrowBookCommand(
    Guid BookId,
    Guid MemberId,
    int DurationDays = 14);

public sealed record MemberSummary(
    Guid Id,
    string FullName,
    string Email,
    string MemberType,
    int MaxActiveLoans);

public sealed record LoanSummary(
    Guid Id,
    Guid BookId,
    string BookTitle,
    Guid MemberId,
    DateTime BorrowedAtUtc,
    DateTime DueAtUtc,
    string Status,
    DateTime? ReturnedAtUtc,
    bool IsOverdue,
    decimal OverdueFine);
