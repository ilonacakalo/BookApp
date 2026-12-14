using BookApp.Contracts;

namespace Client.Services;

public interface IBookDetailsApiClient
{
    Task<BookDetailResponse?> GetBookAsync(int id, CancellationToken cancellationToken = default);
}
