using BookApp.DAL.Data;
using BookApp.Domain.Repositories;

namespace BookApp.DAL.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly BookAppContext _context;

    public UnitOfWork(BookAppContext context)
    {
        _context = context;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}
