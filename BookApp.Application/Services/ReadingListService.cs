using BookApp.Application.Mappings;
using BookApp.Contracts;
using BookApp.Domain.Entities;
using BookApp.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookApp.Application.Services
{
    public class ReadingListService : IReadingListService
    {
        private readonly IReadingListRepository _repository;
        private readonly IBookDetailsRepository _bookRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ReadingListService(
            IReadingListRepository repository,
            IBookDetailsRepository bookRepository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _bookRepository = bookRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<IReadOnlyList<ReadingListItemResponse>> GetAsync(
            int userId,
            CancellationToken cancellationToken = default)
        {
            var entries = await _repository.GetEntriesAsync(
                userId, cancellationToken);

            return entries
                .Select(entry => entry.ToResponse())
                .ToList();
        }

        public async Task<ReadingListAddResult> AddBookAsync(
            int userId,
            int bookId,
            ReadingListStatus status,
            CancellationToken cancellationToken = default)
        {
            var book = await _bookRepository.GetByIdAsync(
                bookId, cancellationToken);

            if (book == null)
                return ReadingListAddResult.BookNotFound;

            if (await _repository.ContainsBookAsync(userId, bookId, cancellationToken))
                return ReadingListAddResult.AlreadyInList;

            var item = ReadingListItem.For(bookId, DateTime.UtcNow)
                .WithStatus(status.ToDomain())
                .Build();

            await _repository.AddItemAsync(
                userId, item, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return ReadingListAddResult.Added;
        }

        public async Task<bool> ChangeStatusAsync(
            int userId,
            int bookId,
            ReadingListStatus status,
            CancellationToken cancellationToken = default)
        {
            var item = await _repository.GetItemAsync(
                userId, bookId, cancellationToken);

            if (item == null)
                return false;

            item.ChangeStatus(status.ToDomain(), DateTime.UtcNow);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<ReadingProgressResult> UpdateProgressAsync(
            int userId,
            int bookId,
            UpdateReadingProgressRequest request,
            CancellationToken cancellationToken = default)
        {
            var item = await _repository.GetItemAsync(
                userId, bookId, cancellationToken);

            if (item == null)
                return ReadingProgressResult.NotFound;

            int percent;

            if (request.Percent != null)
            {
                percent = request.Percent.Value;
            }
            else
            {
                var book = await _bookRepository.GetByIdAsync(
                    bookId, cancellationToken);

                if (book == null || book.PageCount is null or <= 0)
                    return ReadingProgressResult.PageCountUnknown;

                var page = request.CurrentPage ?? 0;
                var pageCount = book.PageCount.Value;

                if (page > pageCount)
                    return ReadingProgressResult.PageOutOfRange;

                percent = (int)(page * 100L / pageCount);
            }

            item.UpdateProgress(percent, DateTime.UtcNow);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return ReadingProgressResult.Updated;
        }

        public async Task<bool> RemoveBookAsync(
            int userId,
            int bookId,
            CancellationToken cancellationToken = default)
        {
            var removed = await _repository.RemoveBookAsync(
                userId, bookId, cancellationToken);

            if (!removed)
                return false;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
