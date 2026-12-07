using BookApp.DAL.Data;
using BookApp.DAL.Search.Filters;
using BookApp.DAL.Search.Sorting;
using BookApp.Domain.Enums;
using BookApp.Domain.Interfaces;
using BookApp.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace BookApp.DAL.Repositories;

public class BookSearchRepository : IBookSearchRepository
{
    private readonly BookAppContext _context;
    private readonly IReadOnlyList<IBookSearchFilter> _filters;
    private readonly IReadOnlyDictionary<BookSortOrder, IBookSortStrategy> _sortStrategies;

    public BookSearchRepository(BookAppContext context, IEnumerable<IBookSearchFilter> filters,
        IEnumerable<IBookSortStrategy> sortStrategies)
    {
        _context = context;
        _filters = filters.ToList();
        _sortStrategies = sortStrategies.ToDictionary(s => s.SortOrder);
    }

    public async Task<BookSearchPage> SearchAsync(BookSearchCriteria criteria, CancellationToken cancellationToken = default)
    {
        var query = _filters.Aggregate(_context.Books.Where(b => !b.IsArchived), (books, filter) => filter.Apply(books, criteria));

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await GetSortStrategy(criteria.Sort)
            .Apply(query)
            .AsSingleQuery()
            .Skip((criteria.Page - 1) * criteria.PageSize)
            .Take(criteria.PageSize)
            .Select(b => new BookSearchItem
            {
                Id = b.Id,
                Title = b.Title,
                PublicationYear = b.PublicationYear,
                CoverImageUrl = b.CoverImageUrl,
                Authors = b.BookAuthors.Select(ba => ba.Author.Name).OrderBy(name => name).ToList(),
                Subjects = b.BookSubjects.Select(bs => bs.Subject.Name).OrderBy(name => name).ToList(),
                AverageRating = b.Reviews.Average(r => (double?)r.Rating),
                ReviewCount = b.Reviews.Count,
                IsAvailable = b.Copies.Any(c => c.IsAvailable)
            })
            .ToListAsync(cancellationToken);

        return new BookSearchPage { Items = items, TotalCount = totalCount };
    }

    private IBookSortStrategy GetSortStrategy(BookSortOrder sort) =>
        _sortStrategies.TryGetValue(sort, out var strategy)
            ? strategy
            : throw new ArgumentOutOfRangeException(nameof(sort), sort, "No sort strategy is registered for this sort order.");
}
