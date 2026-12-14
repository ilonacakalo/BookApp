using BookApp.Contracts;
using BookApp.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookApp.API.Controllers;

[Authorize]
[ApiController]
[Route("api/books")]
public class BooksController : ControllerBase
{
    private readonly IBookSearchService _bookSearchService;
    private readonly IBookDetailsService _bookDetailsService;

    public BooksController(IBookSearchService bookSearchService, IBookDetailsService bookDetailsService)
    {
        _bookSearchService = bookSearchService;
        _bookDetailsService = bookDetailsService;
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] BookSearchRequest request, CancellationToken cancellationToken)
    {
        var result = await _bookSearchService.SearchAsync(request, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var book = await _bookDetailsService.GetByIdAsync(id, cancellationToken);

        return book == null ? NotFound() : Ok(book);
    }
}
