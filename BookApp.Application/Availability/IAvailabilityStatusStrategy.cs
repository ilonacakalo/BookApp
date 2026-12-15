namespace BookApp.Application.Availability;

/// <summary>
/// Strategy (behavioral pattern): each implementation describes the availability of a book
/// in its own way. The caller depends only on this interface.
/// </summary>
public interface IAvailabilityStatusStrategy
{
    string Describe(int availableCopies, int totalCopies);
}
