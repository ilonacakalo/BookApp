using BookApp.Domain.Entities;
using BookApp.Domain.Enums;

namespace BookApp.DAL.Search.Sorting;

public class TitleSortStrategy : IBookSortStrategy
{
    public BookSortOrder SortOrder => BookSortOrder.Title;

    public IOrderedQueryable<Book> Apply(IQueryable<Book> books) => books
        .OrderBy(b => b.Title)
        .ThenBy(b => b.Id);
}
