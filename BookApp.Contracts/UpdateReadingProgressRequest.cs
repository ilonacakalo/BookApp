using System.ComponentModel.DataAnnotations;

namespace BookApp.Contracts;

public class UpdateReadingProgressRequest : IValidatableObject
{
    [Range(0, 100, ErrorMessage = "Percentage must be between 0 and 100")]
    public int? Percent { get; set; }

    [Range(0, 100000, ErrorMessage = "Page must be a positive number")]
    public int? CurrentPage { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if ((Percent == null) == (CurrentPage == null))
        {
            yield return new ValidationResult(
                "Provide either a percentage or the current page",
                new[] { nameof(Percent), nameof(CurrentPage) });
        }
    }
}
