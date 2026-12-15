using BookApp.API.Services;
using BookApp.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BookApp.Contracts;

namespace BookApp.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/reading-list")]
    public class ReadingListController : ControllerBase
    {
        private readonly IReadingListService _service;
        private readonly IAuthSessionService _auth;

        public ReadingListController(
            IReadingListService service,
            IAuthSessionService auth)
        {
            _service = service;
            _auth = auth;
        }

        [HttpGet]
        public async Task<IActionResult> Get(
            CancellationToken cancellationToken)
        {
            var userId = _auth.GetCurrentUserId();

            if (userId == null)
                return Unauthorized();

            var result = await _service.GetAsync(
                userId.Value, cancellationToken);

            return Ok(result);
        }

        [HttpPost("items")]
        public async Task<IActionResult> Add(
            [FromBody] AddToReadingListRequest request,
            CancellationToken cancellationToken)
        {
            var userId = _auth.GetCurrentUserId();

            if (userId == null)
                return Unauthorized();

            if (request.BookId <= 0)
                return BadRequest();

            var result = await _service.AddBookAsync(
                userId.Value,
                request.BookId,
                request.Status,
                cancellationToken);

            return result switch
            {
                ReadingListAddResult.BookNotFound => NotFound(new { message = "Book not found." }),
                ReadingListAddResult.AlreadyInList => Conflict(new { message = "This book is already in your reading list." }),
                _ => StatusCode(StatusCodes.Status201Created)
            };
        }

        [HttpPut("items/{bookId:int}/status")]
        public async Task<IActionResult> ChangeStatus(
            int bookId,
            [FromBody] UpdateReadingStatusRequest request,
            CancellationToken cancellationToken)
        {
            var userId = _auth.GetCurrentUserId();

            if (userId == null)
                return Unauthorized();

            var changed = await _service.ChangeStatusAsync(
                userId.Value,
                bookId,
                request.Status!.Value,
                cancellationToken);

            return changed
                ? NoContent()
                : NotFound();
        }

        [HttpPut("items/{bookId:int}/progress")]
        public async Task<IActionResult> UpdateProgress(
            int bookId,
            [FromBody] UpdateReadingProgressRequest request,
            CancellationToken cancellationToken)
        {
            var userId = _auth.GetCurrentUserId();

            if (userId == null)
                return Unauthorized();

            var result = await _service.UpdateProgressAsync(
                userId.Value,
                bookId,
                request,
                cancellationToken);

            return result switch
            {
                ReadingProgressResult.NotFound => NotFound(),
                ReadingProgressResult.PageCountUnknown => BadRequest(new { message = "The page count of this book is unknown. Enter a percentage instead." }),
                ReadingProgressResult.PageOutOfRange => BadRequest(new { message = "That page is beyond the last page of this book." }),
                _ => NoContent()
            };
        }

        [HttpDelete("items/{bookId:int}")]
        public async Task<IActionResult> Remove(
            int bookId,
            CancellationToken cancellationToken)
        {
            var userId = _auth.GetCurrentUserId();

            if (userId == null)
                return Unauthorized();

            var removed = await _service.RemoveBookAsync(
                userId.Value,
                bookId,
                cancellationToken);

            return removed
                ? NoContent()
                : NotFound();
        }
    }
}
