using BookLibrary.Application.Catalog;
using Microsoft.AspNetCore.Mvc;

namespace BookLibrary.WebApi.Controllers;

/// <summary>
/// Тонкий контролер для Bounded Context "Catalog".
/// Не містить бізнес-логіки та доступу до даних — лише делегує виклики у CatalogService.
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
    public async Task<ActionResult<IReadOnlyList<BookSummary>>> GetAll(CancellationToken cancellationToken)
    {
        var books = await _catalogService.GetAllBooksAsync(cancellationToken);
        return Ok(books);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BookSummary>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var book = await _catalogService.GetBookByIdAsync(id, cancellationToken);
        return book is null ? NotFound() : Ok(book);
    }

    [HttpPost]
    public async Task<ActionResult<BookSummary>> Create(
        [FromBody] CreateBookCommand command,
        CancellationToken cancellationToken)
    {
        var created = await _catalogService.AddBookAsync(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPost("{id:guid}/copies")]
    public async Task<ActionResult<BookSummary>> AddCopies(
        Guid id,
        [FromBody] AddCopiesRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await _catalogService.AddBookCopiesAsync(id, request.Count, cancellationToken);
        return Ok(updated);
    }
}

public sealed record AddCopiesRequest(int Count);
