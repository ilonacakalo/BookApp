using System.Text.Json.Serialization;

namespace BookApp.Contracts;

[JsonConverter(typeof(JsonStringEnumConverter<ReadingListStatus>))]
public enum ReadingListStatus
{
    WantToRead = 0,
    Reading = 1,
    Finished = 2
}
