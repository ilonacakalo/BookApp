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
        Task<IReadOnlyList<ReadingListItemResponse>> GetAsync(
            int userId,
            CancellationToken cancellationToken = default);

        Task<ReadingListAddResult> AddBookAsync(
            int userId,
            int bookId,
            ReadingListStatus status,
            CancellationToken cancellationToken = default);

        Task<bool> ChangeStatusAsync(
            int userId,
            int bookId,
            ReadingListStatus status,
            CancellationToken cancellationToken = default);

        Task<ReadingProgressResult> UpdateProgressAsync(
            int userId,
            int bookId,
            UpdateReadingProgressRequest request,
            CancellationToken cancellationToken = default);

        Task<bool> RemoveBookAsync(
            int userId,
            int bookId,
            CancellationToken cancellationToken = default);
    }
}
