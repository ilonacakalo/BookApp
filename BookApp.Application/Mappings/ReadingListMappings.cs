using BookApp.Contracts;
using BookApp.Domain.Enums;
using BookApp.Domain.Models;

namespace BookApp.Application.Mappings;

public static class ReadingListMappings
{
    public static ReadingStatus ToDomain(this ReadingListStatus status) => status switch
    {
        ReadingListStatus.WantToRead => ReadingStatus.WantToRead,
        ReadingListStatus.Reading => ReadingStatus.Reading,
        ReadingListStatus.Finished => ReadingStatus.Finished,
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, "Unknown reading status.")
    };

    public static ReadingListStatus ToContract(this ReadingStatus status) => status switch
    {
        ReadingStatus.WantToRead => ReadingListStatus.WantToRead,
        ReadingStatus.Reading => ReadingListStatus.Reading,
        ReadingStatus.Finished => ReadingListStatus.Finished,
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, "Unknown reading status.")
    };

    public static ReadingListItemResponse ToResponse(this ReadingListEntry entry) => new()
    {
        Book = entry.Book.ToResponse(),
        Status = entry.Status.ToContract(),
        ProgressPercent = entry.ProgressPercent,
        AddedAt = entry.AddedAt,
        StartedAt = entry.StartedAt,
        FinishedAt = entry.FinishedAt
    };
}
