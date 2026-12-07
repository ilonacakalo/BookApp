using BookApp.Domain.Models;

namespace BookApp.Domain.Interfaces;

public interface IBookSearchRepository
{
    Task<BookSearchPage> SearchAsync(BookSearchCriteria criteria, CancellationToken cancellationToken = default);
}
