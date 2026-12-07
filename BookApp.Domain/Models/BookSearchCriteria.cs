using BookApp.Domain.Enums;

namespace BookApp.Domain.Models;

public class BookSearchCriteria
{
    public string? Query { get; init; }
    public int? SubjectId { get; init; }
    public bool AvailableOnly { get; init; }
    public BookSortOrder Sort { get; init; } = BookSortOrder.Title;
    public int Page { get; init; } = 1;
    public int PageSize { get; init; }
}
