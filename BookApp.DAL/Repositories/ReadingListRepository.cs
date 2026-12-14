using BookApp.DAL.Data;
using BookApp.Domain.Entities;
using BookApp.Domain.Interfaces;
using BookApp.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookApp.DAL.Repositories
{
    public class ReadingListRepository : IReadingListRepository
    {
        private readonly BookAppContext _context;

        public ReadingListRepository(BookAppContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<BookDetails>> GetBooksAsync(
            int userId,
            CancellationToken cancellationToken = default)
        {
            return await _context.ReadingLists
                .AsNoTracking()
                .Where(x => x.UserId == userId)
                .SelectMany(x => x.Books)
                .Where(b => !b.IsArchived)
                .Select(b => new BookDetails
                {
                    Id = b.Id,
                    Title = b.Title,
                    PublicationYear = b.PublicationYear,
                    Description = b.Description,
                    PageCount = b.PageCount,
                    Isbn = b.Isbn,
                    CoverImageUrl = b.CoverImageUrl,

                    Authors = b.BookAuthors
                        .Select(ba => ba.Author.Name)
                        .OrderBy(name => name)
                        .ToList(),

                    Subjects = b.BookSubjects
                        .Select(bs => bs.Subject.Name)
                        .OrderBy(name => name)
                        .ToList(),

                    AverageRating = b.Reviews
                        .Average(r => (double?)r.Rating),

                    ReviewCount = b.Reviews.Count,

                    IsAvailable = b.Copies.Any(c => c.IsAvailable)
                })
                .OrderBy(b => b.Title)
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> AddBookAsync(
            int userId,
            int bookId,
            CancellationToken cancellationToken = default)
        {
            var list = await _context.ReadingLists
                .Include(x => x.Books)
                .FirstOrDefaultAsync(
                    x => x.UserId == userId,
                    cancellationToken);

            if (list == null)
            {
                list = new ReadingList
                {
                    UserId = userId
                };

                await _context.ReadingLists.AddAsync(
                    list, cancellationToken);
            }

            if (list.Books.Any(x => x.Id == bookId))
                return false;

            var book = await _context.Books
                .FirstOrDefaultAsync(
                    x => x.Id == bookId && !x.IsArchived,
                    cancellationToken);

            if (book == null)
                return false;

            list.Books.Add(book);

            return true;
        }

        public async Task<bool> RemoveBookAsync(
            int userId,
            int bookId,
            CancellationToken cancellationToken = default)
        {
            var list = await _context.ReadingLists
                .Include(x => x.Books)
                .FirstOrDefaultAsync(
                    x => x.UserId == userId,
                    cancellationToken);

            if (list == null)
                return false;

            var book = list.Books.FirstOrDefault(
                x => x.Id == bookId);

            if (book == null)
                return false;

            list.Books.Remove(book);

            return true;
        }
    }
}
