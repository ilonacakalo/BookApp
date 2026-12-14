using BookApp.Contracts;

namespace Client.Models;

public static class ReadingListStatusLabels
{
    public static string ToLabel(this ReadingListStatus status) => status switch
    {
        ReadingListStatus.WantToRead => "Want to read",
        ReadingListStatus.Reading => "Reading",
        ReadingListStatus.Finished => "Finished",
        _ => status.ToString()
    };
}
