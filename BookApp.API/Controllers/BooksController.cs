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

    public BooksController(IBookSearchService bookSearchService)
    {
        _bookSearchService = bookSearchService;
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] BookSearchRequest request, CancellationToken cancellationToken)
    {
        var result = await _bookSearchService.SearchAsync(request, cancellationToken);

        return Ok(result);
    }
}
