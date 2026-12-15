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

        public async Task<IReadOnlyList<ReadingListEntry>> GetEntriesAsync(
            int userId,
            CancellationToken cancellationToken = default)
        {
            return await _context.ReadingListItems
                .AsNoTracking()
                .Where(x => x.ReadingList.UserId == userId && !x.Book.IsArchived)
                .OrderBy(x => x.Book.Title)
                .Select(x => new ReadingListEntry
                {
                    Status = x.Status,
                    ProgressPercent = x.ProgressPercent,
                    AddedAt = x.AddedAt,
                    StartedAt = x.StartedAt,
                    FinishedAt = x.FinishedAt,

                    Book = new BookDetails
                    {
                        Id = x.Book.Id,
                        Title = x.Book.Title,
                        PublicationYear = x.Book.PublicationYear,
                        Description = x.Book.Description,
                        PageCount = x.Book.PageCount,
                        Isbn = x.Book.Isbn,
                        CoverImageUrl = x.Book.CoverImageUrl,

                        Authors = x.Book.BookAuthors
                            .Select(ba => ba.Author.Name)
                            .OrderBy(name => name)
                            .ToList(),

                        Subjects = x.Book.BookSubjects
                            .Select(bs => bs.Subject.Name)
                            .OrderBy(name => name)
                            .ToList(),

                        AverageRating = x.Book.Reviews
                            .Average(r => (double?)r.Rating),

                        ReviewCount = x.Book.Reviews.Count,

                        IsAvailable = x.Book.Copies.Any(c => c.IsAvailable),

                        AvailableCopies = x.Book.Copies.Count(c => c.IsAvailable),

                        TotalCopies = x.Book.Copies.Count
                    }
                })
                .AsSingleQuery()
                .ToListAsync(cancellationToken);
        }

        public Task<bool> ContainsBookAsync(
            int userId,
            int bookId,
            CancellationToken cancellationToken = default)
        {
            return _context.ReadingListItems
                .AnyAsync(
                    x => x.ReadingList.UserId == userId && x.BookId == bookId,
                    cancellationToken);
        }

        public Task<ReadingListItem?> GetItemAsync(
            int userId,
            int bookId,
            CancellationToken cancellationToken = default)
        {
            return _context.ReadingListItems
                .FirstOrDefaultAsync(
                    x => x.ReadingList.UserId == userId && x.BookId == bookId,
                    cancellationToken);
        }

        public async Task AddItemAsync(
            int userId,
            ReadingListItem item,
            CancellationToken cancellationToken = default)
        {
            var list = await _context.ReadingLists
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

            list.Items.Add(item);
        }

        public async Task<bool> RemoveBookAsync(
            int userId,
            int bookId,
            CancellationToken cancellationToken = default)
        {
            var item = await GetItemAsync(
                userId, bookId, cancellationToken);

            if (item == null)
                return false;

            _context.ReadingListItems.Remove(item);

            return true;
        }
    }
}
