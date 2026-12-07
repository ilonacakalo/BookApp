using BookApp.Domain.Entities;
using BookApp.Domain.Models;

namespace BookApp.DAL.Search.Filters;

public class SubjectFilter : IBookSearchFilter
{
    public IQueryable<Book> Apply(IQueryable<Book> books, BookSearchCriteria criteria)
    {
        if (criteria.SubjectId == null)
        {
            return books;
        }

        var subjectId = criteria.SubjectId.Value;

        return books.Where(b => b.BookSubjects.Any(bs => bs.SubjectId == subjectId));
    }
}
