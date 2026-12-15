namespace BookApp.Application.Availability;

public class AvailableStatusStrategy : IAvailabilityStatusStrategy
{
    public string Describe(int availableCopies, int totalCopies) =>
        $"{availableCopies} of {totalCopies} {(totalCopies == 1 ? "copy" : "copies")} available for borrowing";
}
