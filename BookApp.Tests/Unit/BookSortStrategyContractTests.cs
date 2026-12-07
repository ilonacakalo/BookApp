using BookApp.DAL;
using BookApp.DAL.Search.Sorting;
using BookApp.Domain.Entities;
using BookApp.Domain.Enums;
using Microsoft.Extensions.DependencyInjection;

namespace BookApp.Tests.Unit;

public class BookSortStrategyContractTests
{
    private static readonly IReadOnlyList<IBookSortStrategy> Strategies = new ServiceCollection()
        .AddDataAccess("Server=unused")
        .BuildServiceProvider()
        .GetServices<IBookSortStrategy>()
        .ToList();

    public static TheoryData<BookSortOrder> SortOrders()
    {
        var data = new TheoryData<BookSortOrder>();
        foreach (var strategy in Strategies)
        {
            data.Add(strategy.SortOrder);
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(SortOrders))]
    public void Apply_ReturnsEveryBookExactlyOnce(BookSortOrder sort)
    {
        var books = CreateBooks();

        var sorted = StrategyFor(sort).Apply(books.AsQueryable()).ToList();

        Assert.Equal(books.Select(b => b.Id).Order(), sorted.Select(b => b.Id).Order());
    }

    [Theory]
    [MemberData(nameof(SortOrders))]
    public void Apply_IsIndependentOfInputOrder(BookSortOrder sort)
    {
        var books = CreateBooks();
        var strategy = StrategyFor(sort);

        var sorted = strategy.Apply(books.AsQueryable()).Select(b => b.Id).ToList();
        var sortedFromReversedInput = strategy.Apply(Enumerable.Reverse(books).AsQueryable()).Select(b => b.Id).ToList();

        Assert.Equal(sorted, sortedFromReversedInput);
    }

    private static IBookSortStrategy StrategyFor(BookSortOrder sort) => Strategies.Single(s => s.SortOrder == sort);

    private static List<Book> CreateBooks()
    {
        var created = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        return
        [
            NewBook(1, "Twin", 2010, created, [4]),
            NewBook(2, "Twin", 2010, created, [4]),
            NewBook(3, "Twin", 2010, created, [4]),
            NewBook(4, "Alpha", null, created, []),
            NewBook(5, "Beta", null, created, []),
            NewBook(6, "Gamma", 2020, created.AddDays(1), [5, 3]),
            NewBook(7, "Delta", 2020, created.AddDays(1), [5, 3])
        ];
    }

    private static Book NewBook(int id, string title, int? year, DateTime createdAt, int[] ratings) => new()
    {
        Id = id,
        Title = title,
        PublicationYear = year,
        CreatedAt = createdAt,
        UpdatedAt = createdAt,
        Reviews = ratings.Select(rating => new Review { Rating = rating, CreatedAt = createdAt }).ToList()
    };
}
