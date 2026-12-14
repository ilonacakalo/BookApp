using BookApp.Domain.Models;

namespace BookApp.Domain.Interfaces;

public interface IBookDetailsRepository
{
    Task<BookDetails?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}
