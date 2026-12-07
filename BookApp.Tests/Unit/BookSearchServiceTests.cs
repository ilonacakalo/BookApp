using BookApp.Application.Services;
using BookApp.Contracts;
using BookApp.Domain.Enums;
using BookApp.Domain.Interfaces;
using BookApp.Domain.Models;

namespace BookApp.Tests.Unit;

public class BookSearchServiceTests
{
    private readonly FakeBookSearchRepository _books = new();
    private readonly BookSearchService _service;

    public BookSearchServiceTests()
    {
        _service = new BookSearchService(_books);
    }

    [Fact]
    public async Task Search_TrimsQuery()
    {
        await _service.SearchAsync(new BookSearchRequest { Query = "  clean code  " });

        Assert.Equal("clean code", _books.LastCriteria!.Query);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Search_BlankQuery_SearchesWithoutText(string? query)
    {
        await _service.SearchAsync(new BookSearchRequest { Query = query });

        Assert.Null(_books.LastCriteria!.Query);
    }

    [Fact]
    public async Task Search_PassesFiltersAndPaging()
    {
        await _service.SearchAsync(new BookSearchRequest
        {
            SubjectId = 3,
            AvailableOnly = true,
            Page = 2,
            PageSize = 10
        });

        var criteria = _books.LastCriteria!;
        Assert.Equal(3, criteria.SubjectId);
        Assert.True(criteria.AvailableOnly);
        Assert.Equal(2, criteria.Page);
        Assert.Equal(10, criteria.PageSize);
    }

    [Theory]
    [InlineData(BookSortOption.Title, BookSortOrder.Title)]
    [InlineData(BookSortOption.Rating, BookSortOrder.Rating)]
    [InlineData(BookSortOption.Newest, BookSortOrder.Newest)]
    public async Task Search_MapsSortOption(BookSortOption option, BookSortOrder expected)
    {
        await _service.SearchAsync(new BookSearchRequest { Sort = option });

        Assert.Equal(expected, _books.LastCriteria!.Sort);
    }

    [Fact]
    public async Task Search_EverySortOption_IsSupported()
    {
        foreach (var option in Enum.GetValues<BookSortOption>())
        {
            await _service.SearchAsync(new BookSearchRequest { Sort = option });
        }
    }

    [Fact]
    public async Task Search_UndefinedSortOption_Throws()
    {
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            _service.SearchAsync(new BookSearchRequest { Sort = (BookSortOption)99 }));
    }

    [Fact]
    public async Task Search_OutOfRangePaging_IsClamped()
    {
        await _service.SearchAsync(new BookSearchRequest { Page = 0, PageSize = 500 });

        Assert.Equal(1, _books.LastCriteria!.Page);
        Assert.Equal(BookSearchRules.MaxPageSize, _books.LastCriteria.PageSize);
    }

    [Fact]
    public async Task Search_ReturnsItemsAndPagingFromRepository()
    {
        _books.Result = new BookSearchPage
        {
            TotalCount = 42,
            Items =
            [
                new BookSearchItem
                {
                    Id = 7,
                    Title = "Clean Code",
                    PublicationYear = 2008,
                    CoverImageUrl = "https://example.com/clean-code.jpg",
                    Authors = ["Robert C. Martin"],
                    Subjects = ["Software Engineering"],
                    AverageRating = 4.5,
                    ReviewCount = 2,
                    IsAvailable = true
                }
            ]
        };

        var response = await _service.SearchAsync(new BookSearchRequest { Page = 3, PageSize = 1 });

        Assert.Equal(42, response.TotalCount);
        Assert.Equal(3, response.Page);
        Assert.Equal(1, response.PageSize);

        var book = Assert.Single(response.Items);
        Assert.Equal(7, book.Id);
        Assert.Equal("Clean Code", book.Title);
        Assert.Equal(2008, book.PublicationYear);
        Assert.Equal("https://example.com/clean-code.jpg", book.CoverImageUrl);
        Assert.Equal(["Robert C. Martin"], book.Authors);
        Assert.Equal(["Software Engineering"], book.Subjects);
        Assert.Equal(4.5, book.AverageRating);
        Assert.Equal(2, book.ReviewCount);
        Assert.True(book.IsAvailable);
    }

    private sealed class FakeBookSearchRepository : IBookSearchRepository
    {
        public BookSearchCriteria? LastCriteria { get; private set; }
        public BookSearchPage Result { get; set; } = new();

        public Task<BookSearchPage> SearchAsync(BookSearchCriteria criteria, CancellationToken cancellationToken = default)
        {
            LastCriteria = criteria;
            return Task.FromResult(Result);
        }
    }
}
