using BookApp.Application.Availability;
using BookApp.Contracts;
using BookApp.Domain.Enums;
using BookApp.Domain.Models;

namespace BookApp.Application.Mappings;

public static class BookMappings
{
    public static BookSortOrder ToDomain(this BookSortOption sort) => sort switch
    {
        BookSortOption.Title => BookSortOrder.Title,
        BookSortOption.Rating => BookSortOrder.Rating,
        BookSortOption.Newest => BookSortOrder.Newest,
        _ => throw new ArgumentOutOfRangeException(nameof(sort), sort, "Unknown sort option.")
    };

    public static BookDetailResponse ToResponse(this BookDetails book) => new()
    {
        Id = book.Id,
        Title = book.Title,
        PublicationYear = book.PublicationYear,
        Description = book.Description,
        PageCount = book.PageCount,
        Isbn = book.Isbn,
        CoverImageUrl = book.CoverImageUrl,
        Authors = book.Authors.ToList(),
        Subjects = book.Subjects.ToList(),
        AverageRating = book.AverageRating,
        ReviewCount = book.ReviewCount,
        IsAvailable = book.IsAvailable,
        AvailableCopies = book.AvailableCopies,
        TotalCopies = book.TotalCopies,
        AvailabilityStatus = AvailabilityStatusStrategyFactory
            .Create(book.AvailableCopies, book.TotalCopies)
            .Describe(book.AvailableCopies, book.TotalCopies)
    };

    public static BookSummaryResponse ToResponse(this BookSearchItem book) => new()
    {
        Id = book.Id,
        Title = book.Title,
        PublicationYear = book.PublicationYear,
        CoverImageUrl = book.CoverImageUrl,
        Authors = book.Authors.ToList(),
        Subjects = book.Subjects.ToList(),
        AverageRating = book.AverageRating,
        ReviewCount = book.ReviewCount,
        IsAvailable = book.IsAvailable
    };
}
