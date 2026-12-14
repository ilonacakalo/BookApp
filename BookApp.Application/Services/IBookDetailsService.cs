using BookApp.Contracts;

namespace BookApp.Application.Services;

public interface IBookDetailsService
{
    Task<BookDetailResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}
