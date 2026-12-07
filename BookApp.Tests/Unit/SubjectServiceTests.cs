using BookApp.Application.Services;
using BookApp.Domain.Entities;
using BookApp.Domain.Interfaces;

namespace BookApp.Tests.Unit;

public class SubjectServiceTests
{
    private readonly FakeSubjectRepository _subjects = new();
    private readonly SubjectService _service;

    public SubjectServiceTests()
    {
        _service = new SubjectService(_subjects);
    }

    [Fact]
    public async Task GetSubjects_ReturnsSubjectsOrderedByName()
    {
        _subjects.Items.AddRange(
        [
            new Subject { Id = 1, Name = "Physics" },
            new Subject { Id = 2, Name = "algorithms" },
            new Subject { Id = 3, Name = "Databases" }
        ]);

        var subjects = await _service.GetSubjectsAsync();

        Assert.Equal(["algorithms", "Databases", "Physics"], subjects.Select(s => s.Name));
        Assert.Equal([2, 3, 1], subjects.Select(s => s.Id));
    }

    [Fact]
    public async Task GetSubjects_NoSubjects_ReturnsEmptyList()
    {
        var subjects = await _service.GetSubjectsAsync();

        Assert.Empty(subjects);
    }

    private sealed class FakeSubjectRepository : ISubjectReadRepository
    {
        public List<Subject> Items { get; } = [];

        public Task<IReadOnlyList<Subject>> GetAllAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<Subject>>(Items.ToList());
    }
}
