namespace BookApp.Contracts;

public class BookSearchResponse
{
    public List<BookSummaryResponse> Items { get; set; } = [];

    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}
