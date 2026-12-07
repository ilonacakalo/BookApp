using BookApp.Domain.Entities;

namespace BookApp.Domain.Interfaces;

public interface ISubjectReadRepository
{
    Task<IReadOnlyList<Subject>> GetAllAsync(CancellationToken cancellationToken = default);
}
