namespace BookApp.Application.Availability;

/// <summary>
/// Factory (creational pattern): decides which availability strategy to create for a book,
/// so callers never instantiate a concrete strategy themselves.
/// </summary>
public static class AvailabilityStatusStrategyFactory
{
    public static IAvailabilityStatusStrategy Create(int availableCopies, int totalCopies)
    {
        if (totalCopies <= 0)
        {
            return new NoCopiesStatusStrategy();
        }

        return availableCopies > 0
            ? new AvailableStatusStrategy()
            : new AllBorrowedStatusStrategy();
    }
}
