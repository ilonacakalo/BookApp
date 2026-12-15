using BookApp.Contracts;

namespace Client.Services;

public interface IReadingListApiClient
{
    Task<IReadOnlyList<ReadingListItemResponse>> GetAsync(CancellationToken cancellationToken = default);
    Task AddAsync(int bookId, ReadingListStatus status, CancellationToken cancellationToken = default);
    Task ChangeStatusAsync(int bookId, ReadingListStatus status, CancellationToken cancellationToken = default);
    Task UpdateProgressAsync(int bookId, UpdateReadingProgressRequest request, CancellationToken cancellationToken = default);
    Task RemoveAsync(int bookId, CancellationToken cancellationToken = default);
}
