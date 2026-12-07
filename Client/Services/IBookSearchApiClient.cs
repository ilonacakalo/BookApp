using BookApp.Contracts;

namespace Client.Services;

public interface IBookSearchApiClient
{
    Task<BookSearchResponse> SearchAsync(BookSearchRequest request, CancellationToken cancellationToken = default);
}
