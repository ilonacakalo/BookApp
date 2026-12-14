using BookApp.Application.Mappings;
using BookApp.Contracts;
using BookApp.Domain.Interfaces;

namespace BookApp.Application.Services;

public class BookDetailsService : IBookDetailsService
{
    private readonly IBookDetailsRepository _bookDetailsRepository;

    public BookDetailsService(IBookDetailsRepository bookDetailsRepository)
    {
        _bookDetailsRepository = bookDetailsRepository;
    }

    public async Task<BookDetailResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var book = await _bookDetailsRepository.GetByIdAsync(id, cancellationToken);

        return book?.ToResponse();
    }
}
