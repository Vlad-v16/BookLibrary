using BookLibrary.Application.Catalog;
using BookLibrary.Application.Catalog.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace BookLibrary.WebApi.Controllers;

/// <summary>
/// Тонкий контролер для Bounded Context "Catalog".
/// Працює виключно з DTO (BookListItemDto, BookDetailsDto, CreateBookRequestDto, AddBookCopiesRequestDto).
/// </summary>
[ApiController]
[Route("api/books")]
public sealed class BooksController : ControllerBase
{
    private readonly ICatalogService _catalogService;

    public BooksController(ICatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<BookListItemDto>>> GetAll(CancellationToken cancellationToken)
    {
        var books = await _catalogService.GetAllBooksAsync(cancellationToken);
        return Ok(books);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BookDetailsDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var book = await _catalogService.GetBookByIdAsync(id, cancellationToken);
        return book is null ? NotFound() : Ok(book);
    }

    [HttpPost]
    public async Task<ActionResult<BookDetailsDto>> Create(
        [FromBody] CreateBookRequestDto request,
        CancellationToken cancellationToken)
    {
        var created = await _catalogService.AddBookAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPost("{id:guid}/copies")]
    public async Task<ActionResult<BookDetailsDto>> AddCopies(
        Guid id,
        [FromBody] AddBookCopiesRequestDto request,
        CancellationToken cancellationToken)
    {
        var updated = await _catalogService.AddBookCopiesAsync(id, request, cancellationToken);
        return Ok(updated);
    }
}
