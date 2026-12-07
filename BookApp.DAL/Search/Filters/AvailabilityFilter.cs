using BookApp.Domain.Entities;
using BookApp.Domain.Models;

namespace BookApp.DAL.Search.Filters;

public class AvailabilityFilter : IBookSearchFilter
{
    public IQueryable<Book> Apply(IQueryable<Book> books, BookSearchCriteria criteria)
    {
        if (!criteria.AvailableOnly)
        {
            return books;
        }

        return books.Where(b => b.Copies.Any(c => c.IsAvailable));
    }
}
