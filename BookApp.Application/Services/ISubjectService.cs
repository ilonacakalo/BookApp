using BookApp.Contracts;

namespace BookApp.Application.Services;

public interface ISubjectService
{
    Task<IReadOnlyList<SubjectResponse>> GetSubjectsAsync(CancellationToken cancellationToken = default);
}
