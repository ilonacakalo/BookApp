using BookApp.Domain.Entities;
using BookApp.Domain.Enums;

namespace BookApp.Tests.Unit;

public class ReadingListProgressTests
{
    private static readonly DateTime AddedAt = new(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime ChangedAt = new(2026, 12, 5, 18, 30, 0, DateTimeKind.Utc);

    private static ReadingListItem NewItem(ReadingStatus status = ReadingStatus.WantToRead) =>
        ReadingListItem.For(7, AddedAt).WithStatus(status).Build();

    [Theory]
    [InlineData(ReadingStatus.WantToRead, 0)]
    [InlineData(ReadingStatus.Reading, 0)]
    [InlineData(ReadingStatus.Finished, 100)]
    public void Build_SetsInitialProgressFromStatus(ReadingStatus status, int expected)
    {
        Assert.Equal(expected, NewItem(status).ProgressPercent);
    }

    [Fact]
    public void UpdateProgress_OnWantToRead_StartsReading()
    {
        var item = NewItem();

        item.UpdateProgress(40, ChangedAt);

        Assert.Equal(ReadingStatus.Reading, item.Status);
        Assert.Equal(40, item.ProgressPercent);
        Assert.Equal(ChangedAt, item.StartedAt);
        Assert.Null(item.FinishedAt);
    }

    [Fact]
    public void UpdateProgress_ZeroOnWantToRead_ChangesNothing()
    {
        var item = NewItem();

        item.UpdateProgress(0, ChangedAt);

        Assert.Equal(ReadingStatus.WantToRead, item.Status);
        Assert.Equal(0, item.ProgressPercent);
        Assert.Null(item.StartedAt);
    }

    [Fact]
    public void UpdateProgress_WhileReading_KeepsStartDate()
    {
        var item = NewItem(ReadingStatus.Reading);

        item.UpdateProgress(25, ChangedAt);
        item.UpdateProgress(60, ChangedAt.AddDays(1));

        Assert.Equal(ReadingStatus.Reading, item.Status);
        Assert.Equal(60, item.ProgressPercent);
        Assert.Equal(AddedAt, item.StartedAt);
    }

    [Fact]
    public void UpdateProgress_ToHundred_MarksBookAsFinished()
    {
        var item = NewItem(ReadingStatus.Reading);

        item.UpdateProgress(100, ChangedAt);

        Assert.Equal(ReadingStatus.Finished, item.Status);
        Assert.Equal(100, item.ProgressPercent);
        Assert.Equal(ChangedAt, item.FinishedAt);
    }

    [Fact]
    public void UpdateProgress_ToHundredOnWantToRead_StartsAndFinishesBook()
    {
        var item = NewItem();

        item.UpdateProgress(100, ChangedAt);

        Assert.Equal(ReadingStatus.Finished, item.Status);
        Assert.Equal(ChangedAt, item.StartedAt);
        Assert.Equal(ChangedAt, item.FinishedAt);
    }

    [Fact]
    public void UpdateProgress_BelowHundredOnFinished_ReopensBook()
    {
        var item = NewItem(ReadingStatus.Finished);

        item.UpdateProgress(40, ChangedAt);

        Assert.Equal(ReadingStatus.Reading, item.Status);
        Assert.Equal(40, item.ProgressPercent);
        Assert.Null(item.FinishedAt);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void UpdateProgress_OutOfRange_Throws(int percent)
    {
        var item = NewItem(ReadingStatus.Reading);

        Assert.Throws<ArgumentOutOfRangeException>(() => item.UpdateProgress(percent, ChangedAt));
    }

    [Fact]
    public void ChangeStatus_ToFinished_SetsFullProgress()
    {
        var item = NewItem(ReadingStatus.Reading);
        item.UpdateProgress(30, ChangedAt);

        item.ChangeStatus(ReadingStatus.Finished, ChangedAt);

        Assert.Equal(100, item.ProgressPercent);
    }

    [Fact]
    public void ChangeStatus_ToWantToRead_ResetsProgress()
    {
        var item = NewItem(ReadingStatus.Reading);
        item.UpdateProgress(30, ChangedAt);

        item.ChangeStatus(ReadingStatus.WantToRead, ChangedAt);

        Assert.Equal(0, item.ProgressPercent);
    }

    [Fact]
    public void ChangeStatus_FromFinishedToReading_ResetsProgress()
    {
        var item = NewItem(ReadingStatus.Finished);

        item.ChangeStatus(ReadingStatus.Reading, ChangedAt);

        Assert.Equal(0, item.ProgressPercent);
    }
}
