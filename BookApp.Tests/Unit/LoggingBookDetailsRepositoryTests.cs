using BookApp.DAL.Repositories;
using BookApp.Domain.Interfaces;
using BookApp.Domain.Models;
using Microsoft.Extensions.Logging;

namespace BookApp.Tests.Unit;

public class LoggingBookDetailsRepositoryTests
{
    private readonly FakeInnerRepository _inner = new();
    private readonly ListLogger _logger = new();
    private readonly LoggingBookDetailsRepository _repository;

    public LoggingBookDetailsRepositoryTests()
    {
        _repository = new LoggingBookDetailsRepository(_inner, _logger);
    }

    [Fact]
    public async Task GetById_ExistingBook_ReturnsInnerResultAndLogsInformation()
    {
        _inner.Result = new BookDetails { Id = 5, Title = "Clean Code" };

        var book = await _repository.GetByIdAsync(5);

        Assert.Same(_inner.Result, book);
        Assert.Equal(5, _inner.LastId);
        Assert.Equal([LogLevel.Information], _logger.Levels);
    }

    [Fact]
    public async Task GetById_UnknownBook_ReturnsNullAndLogsWarning()
    {
        var book = await _repository.GetByIdAsync(99);

        Assert.Null(book);
        Assert.Equal([LogLevel.Information, LogLevel.Warning], _logger.Levels);
    }

    private sealed class FakeInnerRepository : IBookDetailsRepository
    {
        public BookDetails? Result { get; set; }
        public int? LastId { get; private set; }

        public Task<BookDetails?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            LastId = id;
            return Task.FromResult(Result);
        }
    }

    private sealed class ListLogger : ILogger<LoggingBookDetailsRepository>
    {
        public List<LogLevel> Levels { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            Levels.Add(logLevel);
        }
    }
}
