using System.ComponentModel.DataAnnotations;

namespace BookApp.Contracts;

public class UpdateReadingStatusRequest
{
    [Required(ErrorMessage = "Status is required")]
    [EnumDataType(typeof(ReadingListStatus), ErrorMessage = "Invalid reading status")]
    public ReadingListStatus? Status { get; set; }
}
