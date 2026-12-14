using BookApp.Domain.Entities;
using BookApp.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookApp.Domain.Interfaces
{
    public interface IReadingListRepository
    {
        Task<IReadOnlyList<ReadingListEntry>> GetEntriesAsync(
            int userId,
            CancellationToken cancellationToken = default);

        Task<bool> ContainsBookAsync(
            int userId,
            int bookId,
            CancellationToken cancellationToken = default);

        Task<ReadingListItem?> GetItemAsync(
            int userId,
            int bookId,
            CancellationToken cancellationToken = default);

        Task AddItemAsync(
            int userId,
            ReadingListItem item,
            CancellationToken cancellationToken = default);

        Task<bool> RemoveBookAsync(
            int userId,
            int bookId,
            CancellationToken cancellationToken = default);
    }
}
