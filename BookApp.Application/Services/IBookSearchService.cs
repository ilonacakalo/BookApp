using BookApp.Contracts;

namespace BookApp.Application.Services;

public interface IBookSearchService
{
    Task<BookSearchResponse> SearchAsync(BookSearchRequest request, CancellationToken cancellationToken = default);
}
