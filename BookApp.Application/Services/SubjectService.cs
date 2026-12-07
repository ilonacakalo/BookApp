using BookApp.Application.Mappings;
using BookApp.Contracts;
using BookApp.Domain.Interfaces;

namespace BookApp.Application.Services;

public class SubjectService : ISubjectService
{
    private readonly ISubjectReadRepository _subjectRepository;

    public SubjectService(ISubjectReadRepository subjectRepository)
    {
        _subjectRepository = subjectRepository;
    }

    public async Task<IReadOnlyList<SubjectResponse>> GetSubjectsAsync(CancellationToken cancellationToken = default)
    {
        var subjects = await _subjectRepository.GetAllAsync(cancellationToken);

        return subjects
            .OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase)
            .Select(s => s.ToResponse())
            .ToList();
    }
}
