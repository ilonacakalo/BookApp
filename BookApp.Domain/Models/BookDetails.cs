namespace BookApp.Domain.Models;

public class BookDetails
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public int? PublicationYear { get; init; }
    public string? Description { get; init; }
    public int? PageCount { get; init; }
    public string? Isbn { get; init; }
    public string? CoverImageUrl { get; init; }
    public IReadOnlyList<string> Authors { get; init; } = [];
    public IReadOnlyList<string> Subjects { get; init; } = [];
    public double? AverageRating { get; init; }
    public int ReviewCount { get; init; }
    public bool IsAvailable { get; init; }
    public int AvailableCopies { get; init; }
    public int TotalCopies { get; init; }
}
