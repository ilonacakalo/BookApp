using BookApp.Application.Mappings;
using BookApp.Contracts;
using BookApp.Domain.Interfaces;
using BookApp.Domain.Models;

namespace BookApp.Application.Services;

public class BookSearchService : IBookSearchService
{
    private readonly IBookSearchRepository _bookSearchRepository;

    public BookSearchService(IBookSearchRepository bookSearchRepository)
    {
        _bookSearchRepository = bookSearchRepository;
    }

    public async Task<BookSearchResponse> SearchAsync(BookSearchRequest request, CancellationToken cancellationToken = default)
    {
        var query = request.Query?.Trim();

        var criteria = new BookSearchCriteria
        {
            Query = string.IsNullOrEmpty(query) ? null : query,
            SubjectId = request.SubjectId,
            AvailableOnly = request.AvailableOnly,
            Sort = request.Sort.ToDomain(),
            Page = Math.Clamp(request.Page, 1, BookSearchRules.MaxPage),
            PageSize = Math.Clamp(request.PageSize, 1, BookSearchRules.MaxPageSize)
        };

        var result = await _bookSearchRepository.SearchAsync(criteria, cancellationToken);

        return new BookSearchResponse
        {
            Items = result.Items.Select(item => item.ToResponse()).ToList(),
            TotalCount = result.TotalCount,
            Page = criteria.Page,
            PageSize = criteria.PageSize
        };
    }
}
