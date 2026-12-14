using BookApp.Contracts;

namespace Client.Services;

public class BookDetailsApiClient : ApiClientBase, IBookDetailsApiClient
{
    public BookDetailsApiClient(HttpClient http) : base(http)
    {
    }

    public async Task<BookDetailResponse?> GetBookAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            return await GetAsync<BookDetailResponse>($"api/books/{id}", cancellationToken);
        }
        catch (ApiRequestFailedException exception) when (exception.StatusCode == 404)
        {
            return null;
        }
    }
}
