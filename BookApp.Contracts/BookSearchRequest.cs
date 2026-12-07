using System.ComponentModel.DataAnnotations;

namespace BookApp.Contracts;

public class BookSearchRequest
{
    [StringLength(BookSearchRules.MaxQueryLength, ErrorMessage = BookSearchRules.QueryLengthMessage)]
    public string? Query { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Invalid course topic")]
    public int? SubjectId { get; set; }

    public bool AvailableOnly { get; set; } = false;

    [EnumDataType(typeof(BookSortOption), ErrorMessage = "Invalid sort option")]
    public BookSortOption Sort { get; set; } = BookSortOption.Title;

    [Range(1, BookSearchRules.MaxPage)]
    public int Page { get; set; } = 1;

    [Range(1, BookSearchRules.MaxPageSize)]
    public int PageSize { get; set; } = BookSearchRules.DefaultPageSize;
}
