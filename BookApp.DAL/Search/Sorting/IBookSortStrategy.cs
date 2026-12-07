using BookApp.Domain.Entities;
using BookApp.Domain.Enums;

namespace BookApp.DAL.Search.Sorting;

public interface IBookSortStrategy
{
    BookSortOrder SortOrder { get; }

    IOrderedQueryable<Book> Apply(IQueryable<Book> books);
}
