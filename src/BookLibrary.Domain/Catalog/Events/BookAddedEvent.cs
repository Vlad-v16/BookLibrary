using BookLibrary.Domain.Common;

namespace BookLibrary.Domain.Catalog.Events;

/// <summary>
/// Подія, що фіксує факт додавання нової книги до каталогу.
/// Не містить бізнес-логіки — лише мінімальний набір даних про факт.
/// </summary>
public sealed record BookAddedEvent(
    Guid BookId,
    string Title,
    string Author,
    int TotalCopies,
    DateTime OccurredAtUtc) : IDomainEvent;
