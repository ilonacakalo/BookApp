using BookApp.Contracts;

namespace Client.Services;

public class BookSearchApiClient : ApiClientBase, IBookSearchApiClient
{
    public BookSearchApiClient(HttpClient http) : base(http)
    {
    }

    public async Task<BookSearchResponse> SearchAsync(BookSearchRequest request, CancellationToken cancellationToken = default) =>
        await GetAsync<BookSearchResponse>($"api/books/search?{request.ToQueryString()}", cancellationToken)
        ?? new BookSearchResponse();
}
