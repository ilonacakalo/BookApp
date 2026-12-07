using BookApp.Domain.Entities;
using BookApp.Domain.Enums;

namespace BookApp.DAL.Search.Sorting;

public class NewestSortStrategy : IBookSortStrategy
{
    public BookSortOrder SortOrder => BookSortOrder.Newest;

    public IOrderedQueryable<Book> Apply(IQueryable<Book> books) => books
        .OrderByDescending(b => b.PublicationYear)
        .ThenByDescending(b => b.CreatedAt)
        .ThenByDescending(b => b.Id);
}
