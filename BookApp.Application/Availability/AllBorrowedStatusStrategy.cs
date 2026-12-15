namespace BookApp.Application.Availability;

public class AllBorrowedStatusStrategy : IAvailabilityStatusStrategy
{
    public string Describe(int availableCopies, int totalCopies) =>
        totalCopies == 1
            ? "The only copy is currently borrowed"
            : $"All {totalCopies} copies are currently borrowed";
}
