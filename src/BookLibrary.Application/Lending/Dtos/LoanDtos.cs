namespace BookLibrary.Application.Lending.Dtos;

/// <summary>
/// Компактний DTO для перегляду списку видач (GET /api/loans).
/// </summary>
public sealed record LoanListItemDto(
    Guid Id,
    string BookTitle,
    Guid MemberId,
    DateTime DueAtUtc,
    string Status,
    bool IsOverdue,
    decimal OverdueFine);

/// <summary>
/// Детальний DTO видачі для результатів оформлення та повернення книги.
/// </summary>
public sealed record LoanDetailsDto(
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

/// <summary>
/// Вхідний DTO для оформлення видачі книги (POST /api/loans).
/// </summary>
public sealed record BorrowBookRequestDto(
    Guid BookId,
    Guid MemberId,
    int DurationDays = 14);
