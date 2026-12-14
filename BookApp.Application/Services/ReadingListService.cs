using BookApp.Application.Mappings;
using BookApp.Contracts;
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

        public async Task<IReadOnlyList<BookDetailResponse>> GetAsync(
            int userId,
            CancellationToken cancellationToken = default)
        {
            var books = await _repository.GetBooksAsync(
                userId, cancellationToken);

            return books
                .Select(book => book.ToResponse())
                .ToList();
        }

        public async Task<bool> AddBookAsync(
            int userId,
            int bookId,
            CancellationToken cancellationToken = default)
        {
            var book = await _bookRepository.GetByIdAsync(
                bookId, cancellationToken);

            if (book == null)
                return false;

            var added = await _repository.AddBookAsync(
                userId, bookId, cancellationToken);

            if (!added)
                return false;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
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
