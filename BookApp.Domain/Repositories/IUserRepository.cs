using BookApp.Domain.Entities;

namespace BookApp.Domain.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
    Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);
    Task<bool> UsernameExistsAsync(string username, CancellationToken cancellationToken = default);

    /// <summary>True if the email belongs to any user other than <paramref name="userId"/>.</summary>
    Task<bool> EmailExistsForOtherUserAsync(int userId, string email, CancellationToken cancellationToken = default);

    /// <summary>True if the username belongs to any user other than <paramref name="userId"/>.</summary>
    Task<bool> UsernameExistsForOtherUserAsync(int userId, string username, CancellationToken cancellationToken = default);
}
