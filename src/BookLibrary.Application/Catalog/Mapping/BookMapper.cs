using BookLibrary.Application.Catalog.Dtos;
using BookLibrary.Domain.Catalog;

namespace BookLibrary.Application.Catalog.Mapping;

/// <summary>
/// Спеціалізований мапер між доменною сутністю Book та DTO (SRP + DIP + Transient у DI).
/// </summary>
public interface IBookMapper
{
    BookListItemDto ToListItemDto(Book book);
    BookDetailsDto ToDetailsDto(Book book);
}

public sealed class BookMapper : IBookMapper
{
    public BookListItemDto ToListItemDto(Book book) => new(
        book.Id,
        book.Title,
        book.Author,
        book.IsAvailable);

    public BookDetailsDto ToDetailsDto(Book book) => new(
        book.Id,
        book.Title,
        book.Author,
        book.Isbn.Value,
        book.TotalCopies,
        book.AvailableCopies,
        book.IsAvailable);
}
