namespace BookApp.Contracts;

public class ReadingListItemResponse
{
    public BookDetailResponse Book { get; set; } = new();
    public ReadingListStatus Status { get; set; }
    public int ProgressPercent { get; set; }
    public DateTime AddedAt { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? FinishedAt { get; set; }
}
