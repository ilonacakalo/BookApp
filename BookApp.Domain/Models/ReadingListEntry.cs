using BookApp.Domain.Enums;

namespace BookApp.Domain.Models;

public class ReadingListEntry
{
    public BookDetails Book { get; init; } = new();
    public ReadingStatus Status { get; init; }
    public int ProgressPercent { get; init; }
    public DateTime AddedAt { get; init; }
    public DateTime? StartedAt { get; init; }
    public DateTime? FinishedAt { get; init; }
}
