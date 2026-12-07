using BookApp.Contracts;

namespace Client.Services;

public interface ISubjectApiClient
{
    Task<IReadOnlyList<SubjectResponse>> GetSubjectsAsync(CancellationToken cancellationToken = default);
}
