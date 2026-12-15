namespace BookApp.Application.Availability;

public class NoCopiesStatusStrategy : IAvailabilityStatusStrategy
{
    public string Describe(int availableCopies, int totalCopies) => "No copies have been listed yet";
}
