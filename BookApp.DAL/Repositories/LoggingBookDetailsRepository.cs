using BookApp.Domain.Interfaces;
using BookApp.Domain.Models;
using Microsoft.Extensions.Logging;

namespace BookApp.DAL.Repositories;

/// <summary>
/// Decorator (structural pattern): wraps another <see cref="IBookDetailsRepository"/> and adds
/// logging around the lookup without changing the wrapped repository or its callers.
/// </summary>
public class LoggingBookDetailsRepository : IBookDetailsRepository
{
    private readonly IBookDetailsRepository _inner;
    private readonly ILogger<LoggingBookDetailsRepository> _logger;

    public LoggingBookDetailsRepository(IBookDetailsRepository inner, ILogger<LoggingBookDetailsRepository> logger)
    {
        _inner = inner;
        _logger = logger;
    }

    public async Task<BookDetails?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Loading details for book {BookId}", id);

        var book = await _inner.GetByIdAsync(id, cancellationToken);

        if (book == null)
        {
            _logger.LogWarning("Book {BookId} was not found", id);
        }

        return book;
    }
}
