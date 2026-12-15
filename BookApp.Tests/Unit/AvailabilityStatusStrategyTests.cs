using BookApp.Application.Availability;

namespace BookApp.Tests.Unit;

public class AvailabilityStatusStrategyTests
{
    [Fact]
    public void Factory_NoCopies_CreatesNoCopiesStrategy()
    {
        Assert.IsType<NoCopiesStatusStrategy>(AvailabilityStatusStrategyFactory.Create(0, 0));
    }

    [Fact]
    public void Factory_AllCopiesBorrowed_CreatesAllBorrowedStrategy()
    {
        Assert.IsType<AllBorrowedStatusStrategy>(AvailabilityStatusStrategyFactory.Create(0, 2));
    }

    [Fact]
    public void Factory_SomeCopiesAvailable_CreatesAvailableStrategy()
    {
        Assert.IsType<AvailableStatusStrategy>(AvailabilityStatusStrategyFactory.Create(1, 3));
    }

    [Theory]
    [InlineData(0, 0, "No copies have been listed yet")]
    [InlineData(0, 1, "The only copy is currently borrowed")]
    [InlineData(0, 3, "All 3 copies are currently borrowed")]
    [InlineData(1, 1, "1 of 1 copy available for borrowing")]
    [InlineData(2, 3, "2 of 3 copies available for borrowing")]
    public void Describe_ReturnsExpectedText(int available, int total, string expected)
    {
        var strategy = AvailabilityStatusStrategyFactory.Create(available, total);

        Assert.Equal(expected, strategy.Describe(available, total));
    }
}
