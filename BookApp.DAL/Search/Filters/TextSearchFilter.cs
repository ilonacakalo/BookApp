using BookApp.Domain.Entities;
using BookApp.Domain.Models;

namespace BookApp.DAL.Search.Filters;

public class TextSearchFilter : IBookSearchFilter
{
    public IQueryable<Book> Apply(IQueryable<Book> books, BookSearchCriteria criteria)
    {
        if (string.IsNullOrEmpty(criteria.Query))
        {
            return books;
        }

        var term = criteria.Query.ToLowerInvariant();

        return books.Where(b =>
            b.Title.ToLower().Contains(term) ||
            b.BookAuthors.Any(ba => ba.Author.Name.ToLower().Contains(term)) ||
            b.BookSubjects.Any(bs => bs.Subject.Name.ToLower().Contains(term)));
    }
}
