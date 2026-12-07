using BookApp.DAL;
using BookApp.DAL.Data;
using BookApp.DAL.Search.Filters;
using BookApp.DAL.Search.Sorting;
using BookApp.Domain.Enums;
using BookApp.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BookApp.Tests.Unit;

public class BookSearchSqlTranslationTests
{
    private static readonly IServiceProvider Services = new ServiceCollection()
        .AddDataAccess("Server=unused")
        .BuildServiceProvider();

    public static TheoryData<BookSortOrder> SortOrders()
    {
        var data = new TheoryData<BookSortOrder>();
        foreach (var sort in Enum.GetValues<BookSortOrder>())
        {
            data.Add(sort);
        }

        return data;
    }

    public static TheoryData<string> FilterNames()
    {
        var data = new TheoryData<string>();
        foreach (var filter in Services.GetServices<IBookSearchFilter>())
        {
            data.Add(filter.GetType().Name);
        }

        return data;
    }

    [Fact]
    public void EverySortOrder_HasExactlyOneStrategy()
    {
        var registered = Services.GetServices<IBookSortStrategy>().Select(s => s.SortOrder).Order();

        Assert.Equal(Enum.GetValues<BookSortOrder>(), registered);
    }

    [Theory]
    [MemberData(nameof(SortOrders))]
    public void SortStrategy_TranslatesToSql(BookSortOrder sort)
    {
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<BookAppContext>();
        var strategy = Services.GetServices<IBookSortStrategy>().Single(s => s.SortOrder == sort);

        var sql = strategy.Apply(context.Books).Skip(20).Take(20).ToQueryString();

        Assert.Contains("ORDER BY", sql);
        Assert.DoesNotContain("(SELECT 1)", sql);
    }

    [Theory]
    [MemberData(nameof(FilterNames))]
    public void Filter_TranslatesToSql(string filterName)
    {
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<BookAppContext>();
        var filter = Services.GetServices<IBookSearchFilter>().Single(f => f.GetType().Name == filterName);
        var criteria = new BookSearchCriteria { Query = "50%_off", SubjectId = 3, AvailableOnly = true, PageSize = 20 };

        var sql = filter.Apply(context.Books, criteria).ToQueryString();

        Assert.Contains("WHERE", sql);
    }

    [Theory]
    [MemberData(nameof(FilterNames))]
    public void Filter_WithoutItsCriterion_ReturnsTheQueryUnchanged(string filterName)
    {
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<BookAppContext>();
        var filter = Services.GetServices<IBookSearchFilter>().Single(f => f.GetType().Name == filterName);
        var books = context.Books.AsQueryable();

        var result = filter.Apply(books, new BookSearchCriteria { PageSize = 20 });

        Assert.Same(books, result);
    }
}
