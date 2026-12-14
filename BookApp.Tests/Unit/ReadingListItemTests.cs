using BookApp.Domain.Entities;
using BookApp.Domain.Enums;

namespace BookApp.Tests.Unit;

public class ReadingListItemTests
{
    private static readonly DateTime AddedAt = new(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Build_WithDefaults_IsWantToReadWithoutDates()
    {
        var item = ReadingListItem.For(7, AddedAt).Build();

        Assert.Equal(7, item.BookId);
        Assert.Equal(ReadingStatus.WantToRead, item.Status);
        Assert.Equal(AddedAt, item.AddedAt);
        Assert.Null(item.StartedAt);
        Assert.Null(item.FinishedAt);
    }

    [Fact]
    public void Build_Reading_StartsWhenAdded()
    {
        var item = ReadingListItem.For(7, AddedAt).WithStatus(ReadingStatus.Reading).Build();

        Assert.Equal(ReadingStatus.Reading, item.Status);
        Assert.Equal(AddedAt, item.StartedAt);
        Assert.Null(item.FinishedAt);
    }

    [Fact]
    public void Build_Finished_StartsAndFinishesWhenAdded()
    {
        var item = ReadingListItem.For(7, AddedAt).WithStatus(ReadingStatus.Finished).Build();

        Assert.Equal(AddedAt, item.StartedAt);
        Assert.Equal(AddedAt, item.FinishedAt);
    }

    [Fact]
    public void Build_FinishedWithDates_KeepsTheDates()
    {
        var started = AddedAt.AddDays(-30);
        var finished = AddedAt.AddDays(-2);

        var item = ReadingListItem.For(7, AddedAt)
            .FinishedAt(finished)
            .StartedAt(started)
            .WithStatus(ReadingStatus.Finished)
            .Build();

        Assert.Equal(started, item.StartedAt);
        Assert.Equal(finished, item.FinishedAt);
    }

    [Fact]
    public void Build_WithoutBook_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => ReadingListItem.For(0, AddedAt).Build());
    }

    [Fact]
    public void Build_WantToReadWithStartDate_Throws()
    {
        var builder = ReadingListItem.For(7, AddedAt).StartedAt(AddedAt);

        Assert.Throws<InvalidOperationException>(() => builder.Build());
    }

    [Fact]
    public void Build_ReadingWithFinishDate_Throws()
    {
        var builder = ReadingListItem.For(7, AddedAt).WithStatus(ReadingStatus.Reading).FinishedAt(AddedAt);

        Assert.Throws<InvalidOperationException>(() => builder.Build());
    }

    [Fact]
    public void Build_FinishedBeforeStarted_Throws()
    {
        var builder = ReadingListItem.For(7, AddedAt)
            .WithStatus(ReadingStatus.Finished)
            .StartedAt(AddedAt)
            .FinishedAt(AddedAt.AddDays(-1));

        Assert.Throws<InvalidOperationException>(() => builder.Build());
    }

    [Fact]
    public void Build_UndefinedStatus_Throws()
    {
        var builder = ReadingListItem.For(7, AddedAt).WithStatus((ReadingStatus)99);

        Assert.Throws<InvalidOperationException>(() => builder.Build());
    }

    [Fact]
    public void ChangeStatus_WantToReadToReading_SetsStartDate()
    {
        var item = ReadingListItem.For(7, AddedAt).Build();
        var now = AddedAt.AddDays(1);

        item.ChangeStatus(ReadingStatus.Reading, now);

        Assert.Equal(ReadingStatus.Reading, item.Status);
        Assert.Equal(now, item.StartedAt);
        Assert.Null(item.FinishedAt);
    }

    [Fact]
    public void ChangeStatus_ReadingToFinished_KeepsStartAndSetsFinishDate()
    {
        var item = ReadingListItem.For(7, AddedAt).WithStatus(ReadingStatus.Reading).Build();
        var now = AddedAt.AddDays(5);

        item.ChangeStatus(ReadingStatus.Finished, now);

        Assert.Equal(AddedAt, item.StartedAt);
        Assert.Equal(now, item.FinishedAt);
    }

    [Fact]
    public void ChangeStatus_WantToReadToFinished_SetsBothDates()
    {
        var item = ReadingListItem.For(7, AddedAt).Build();
        var now = AddedAt.AddDays(3);

        item.ChangeStatus(ReadingStatus.Finished, now);

        Assert.Equal(now, item.StartedAt);
        Assert.Equal(now, item.FinishedAt);
    }

    [Fact]
    public void ChangeStatus_FinishedToReading_ClearsFinishDate()
    {
        var item = ReadingListItem.For(7, AddedAt).WithStatus(ReadingStatus.Finished).Build();

        item.ChangeStatus(ReadingStatus.Reading, AddedAt.AddDays(1));

        Assert.Equal(AddedAt, item.StartedAt);
        Assert.Null(item.FinishedAt);
    }

    [Fact]
    public void ChangeStatus_BackToWantToRead_ClearsDates()
    {
        var item = ReadingListItem.For(7, AddedAt).WithStatus(ReadingStatus.Finished).Build();

        item.ChangeStatus(ReadingStatus.WantToRead, AddedAt.AddDays(1));

        Assert.Equal(ReadingStatus.WantToRead, item.Status);
        Assert.Null(item.StartedAt);
        Assert.Null(item.FinishedAt);
    }

    [Fact]
    public void ChangeStatus_SameStatus_ChangesNothing()
    {
        var item = ReadingListItem.For(7, AddedAt).WithStatus(ReadingStatus.Finished).Build();

        item.ChangeStatus(ReadingStatus.Finished, AddedAt.AddDays(10));

        Assert.Equal(AddedAt, item.FinishedAt);
    }

    [Fact]
    public void ChangeStatus_UndefinedStatus_Throws()
    {
        var item = ReadingListItem.For(7, AddedAt).Build();

        Assert.Throws<ArgumentOutOfRangeException>(() => item.ChangeStatus((ReadingStatus)99, AddedAt));
    }
}
