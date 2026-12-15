using BookApp.Contracts;

namespace Client.Services;

public class ReadingListApiClient : ApiClientBase, IReadingListApiClient
{
    public ReadingListApiClient(HttpClient http) : base(http)
    {
    }

    public async Task<IReadOnlyList<ReadingListItemResponse>> GetAsync(CancellationToken cancellationToken = default) =>
        await GetAsync<List<ReadingListItemResponse>>("api/reading-list", cancellationToken) ?? [];

    public Task AddAsync(int bookId, ReadingListStatus status, CancellationToken cancellationToken = default) =>
        PostAsync("api/reading-list/items", new AddToReadingListRequest { BookId = bookId, Status = status }, cancellationToken);

    public Task ChangeStatusAsync(int bookId, ReadingListStatus status, CancellationToken cancellationToken = default) =>
        PutAsync($"api/reading-list/items/{bookId}/status", new UpdateReadingStatusRequest { Status = status }, cancellationToken);

    public Task UpdateProgressAsync(int bookId, UpdateReadingProgressRequest request, CancellationToken cancellationToken = default) =>
        PutAsync($"api/reading-list/items/{bookId}/progress", request, cancellationToken);

    public Task RemoveAsync(int bookId, CancellationToken cancellationToken = default) =>
        DeleteAsync($"api/reading-list/items/{bookId}", cancellationToken);
}
