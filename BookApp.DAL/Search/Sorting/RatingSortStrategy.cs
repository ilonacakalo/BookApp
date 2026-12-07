using BookApp.Domain.Entities;
using BookApp.Domain.Enums;

namespace BookApp.DAL.Search.Sorting;

public class RatingSortStrategy : IBookSortStrategy
{
    public BookSortOrder SortOrder => BookSortOrder.Rating;

    public IOrderedQueryable<Book> Apply(IQueryable<Book> books) => books
        .OrderByDescending(b => b.Reviews.Average(r => (double?)r.Rating))
        .ThenByDescending(b => b.Reviews.Count)
        .ThenBy(b => b.Title)
        .ThenBy(b => b.Id);
}
