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
        Task<IReadOnlyList<BookDetails>> GetBooksAsync(
        int userId,
        CancellationToken cancellationToken = default);

        Task<bool> AddBookAsync(
            int userId,
            int bookId,
            CancellationToken cancellationToken = default);

        Task<bool> RemoveBookAsync(
            int userId,
            int bookId,
            CancellationToken cancellationToken = default);
    }
}
