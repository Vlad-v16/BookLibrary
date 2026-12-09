namespace BookLibrary.Application.Catalog.Dtos;

/// <summary>
/// Компактний DTO для перегляду списку книг (GET /api/books) — передає лише необхідні поля.
/// </summary>
public sealed record BookListItemDto(
    Guid Id,
    string Title,
    string Author,
    bool IsAvailable);

/// <summary>
/// Детальний DTO книги для перегляду картки (GET /api/books/{id}) та результатів мутацій.
/// </summary>
public sealed record BookDetailsDto(
    Guid Id,
    string Title,
    string Author,
    string Isbn,
    int TotalCopies,
    int AvailableCopies,
    bool IsAvailable);

/// <summary>
/// Вхідний DTO для створення нової книги (POST /api/books).
/// </summary>
public sealed record CreateBookRequestDto(
    string Title,
    string Author,
    string Isbn,
    int TotalCopies);

/// <summary>
/// Вхідний DTO для поповнення примірників книги (POST /api/books/{id}/copies).
/// </summary>
public sealed record AddBookCopiesRequestDto(int Count);
