using BookApp.Domain.Entities;
using BookApp.Domain.Models;

namespace BookApp.DAL.Search.Filters;

public interface IBookSearchFilter
{
    IQueryable<Book> Apply(IQueryable<Book> books, BookSearchCriteria criteria);
}
