using BookApp.DAL.Data;
using BookApp.Domain.Entities;
using BookApp.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookApp.DAL.Repositories;

public class SubjectReadRepository : ISubjectReadRepository
{
    private readonly BookAppContext _context;

    public SubjectReadRepository(BookAppContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Subject>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await _context.Subjects.AsNoTracking().ToListAsync(cancellationToken);
}
