namespace BookApp.Contracts;

public class BookSummaryResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int? PublicationYear { get; set; }
    public string? CoverImageUrl { get; set; }
    public List<string> Authors { get; set; } = [];
    public List<string> Subjects { get; set; } = [];
    public double? AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public bool IsAvailable { get; set; }
}
