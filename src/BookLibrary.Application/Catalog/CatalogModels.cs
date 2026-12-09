namespace BookLibrary.Application.Catalog;

public sealed record CreateBookCommand(
    string Title,
    string Author,
    string Isbn,
    int TotalCopies);

public sealed record BookSummary(
    Guid Id,
    string Title,
    string Author,
    string Isbn,
    int TotalCopies,
    int AvailableCopies,
    bool IsAvailable);
