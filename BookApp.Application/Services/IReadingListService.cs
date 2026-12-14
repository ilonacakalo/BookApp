using BookApp.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookApp.Application.Services
{
    public interface IReadingListService
    {
        Task<IReadOnlyList<BookDetailResponse>> GetAsync(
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
