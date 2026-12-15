using BookApp.DAL.Data;
using BookApp.Domain.Interfaces;
using BookApp.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace BookApp.DAL.Repositories;

public class BookDetailsRepository : IBookDetailsRepository
{
    private readonly BookAppContext _context;

    public BookDetailsRepository(BookAppContext context)
    {
        _context = context;
    }

    public async Task<BookDetails?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await _context.Books
            .Where(b => b.Id == id && !b.IsArchived)
            .Select(b => new BookDetails
            {
                Id = b.Id,
                Title = b.Title,
                PublicationYear = b.PublicationYear,
                Description = b.Description,
                PageCount = b.PageCount,
                Isbn = b.Isbn,
                CoverImageUrl = b.CoverImageUrl,
                Authors = b.BookAuthors.Select(ba => ba.Author.Name).OrderBy(name => name).ToList(),
                Subjects = b.BookSubjects.Select(bs => bs.Subject.Name).OrderBy(name => name).ToList(),
                AverageRating = b.Reviews.Average(r => (double?)r.Rating),
                ReviewCount = b.Reviews.Count,
                IsAvailable = b.Copies.Any(c => c.IsAvailable),
                AvailableCopies = b.Copies.Count(c => c.IsAvailable),
                TotalCopies = b.Copies.Count
            })
            .AsSingleQuery()
            .FirstOrDefaultAsync(cancellationToken);
}
