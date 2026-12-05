using BookApp.DAL.Data;
using BookApp.Domain.Entities;
using BookApp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BookApp.DAL.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(BookAppContext context) : base(context)
    {
    }

    public Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default) =>
        Set.FirstOrDefaultAsync(u => u.Username == username, cancellationToken);

    public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default) =>
        Set.AnyAsync(u => u.Email == email, cancellationToken);

    public Task<bool> UsernameExistsAsync(string username, CancellationToken cancellationToken = default) =>
        Set.AnyAsync(u => u.Username == username, cancellationToken);

    public Task<bool> EmailExistsForOtherUserAsync(int userId, string email, CancellationToken cancellationToken = default) =>
        Set.AnyAsync(u => u.Id != userId && u.Email == email, cancellationToken);

    public Task<bool> UsernameExistsForOtherUserAsync(int userId, string username, CancellationToken cancellationToken = default) =>
        Set.AnyAsync(u => u.Id != userId && u.Username == username, cancellationToken);
}
