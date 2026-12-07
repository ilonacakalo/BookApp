using BookApp.Contracts;

namespace Client.Services;

public class SubjectApiClient : ApiClientBase, ISubjectApiClient
{
    public SubjectApiClient(HttpClient http) : base(http)
    {
    }

    public async Task<IReadOnlyList<SubjectResponse>> GetSubjectsAsync(CancellationToken cancellationToken = default) =>
        await GetAsync<List<SubjectResponse>>("api/subjects", cancellationToken) ?? [];
}
