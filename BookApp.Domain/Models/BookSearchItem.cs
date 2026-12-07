namespace BookApp.Domain.Models;

public class BookSearchItem
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public int? PublicationYear { get; init; }
    public string? CoverImageUrl { get; init; }
    public IReadOnlyList<string> Authors { get; init; } = [];
    public IReadOnlyList<string> Subjects { get; init; } = [];
    public double? AverageRating { get; init; }
    public int ReviewCount { get; init; }
    public bool IsAvailable { get; init; }
}
