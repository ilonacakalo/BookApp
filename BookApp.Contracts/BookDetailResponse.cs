namespace BookApp.Contracts;

public class BookDetailResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int? PublicationYear { get; set; }
    public string? Description { get; set; }
    public int? PageCount { get; set; }
    public string? Isbn { get; set; }
    public string? CoverImageUrl { get; set; }
    public List<string> Authors { get; set; } = [];
    public List<string> Subjects { get; set; } = [];
    public double? AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public bool IsAvailable { get; set; }
    public int AvailableCopies { get; set; }
    public int TotalCopies { get; set; }
    public string AvailabilityStatus { get; set; } = string.Empty;
}
