namespace BookApp.Domain.Models;

public class BookSearchPage
{
    public IReadOnlyList<BookSearchItem> Items { get; init; } = [];
    public int TotalCount { get; init; }
}
