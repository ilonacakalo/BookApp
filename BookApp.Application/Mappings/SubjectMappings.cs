using BookApp.Contracts;
using BookApp.Domain.Entities;

namespace BookApp.Application.Mappings;

public static class SubjectMappings
{
    public static SubjectResponse ToResponse(this Subject subject) => new()
    {
        Id = subject.Id,
        Name = subject.Name
    };
}
