using BookApp.DAL.Data;
using BookApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BookApp.Tests.Integration;

public static class TestCatalog
{
    public const string SoftwareEngineering = "Software Engineering";
    public const string Databases = "Databases";
    public const string Physics = "Physics";
    public const string Algorithms = "Algorithms";
    public const string Mathematics = "Mathematics";

    public const string CleanCode = "Clean Code";
    public const string PragmaticProgrammer = "The Pragmatic Programmer";
    public const string IntroductionToAlgorithms = "Introduction to Algorithms";
    public const string DatabaseSystemConcepts = "Database System Concepts";
    public const string DesigningDataIntensive = "Designing Data-Intensive Applications";
    public const string ConcreteMathematics = "Concrete Mathematics";
    public const string CodeComplete = "Code Complete";
    public const string LegacySystemsHandbook = "Legacy Systems Handbook";

    public static readonly string[] ActiveTitlesInTitleOrder =
    [
        CleanCode, CodeComplete, ConcreteMathematics, DatabaseSystemConcepts,
        DesigningDataIntensive, IntroductionToAlgorithms, PragmaticProgrammer
    ];
    
    public static readonly string[] ActiveTitlesInRatingOrder =
    [
        PragmaticProgrammer, IntroductionToAlgorithms, CleanCode, DatabaseSystemConcepts,
        DesigningDataIntensive, CodeComplete, ConcreteMathematics
    ];
    
    public static readonly string[] ActiveTitlesInNewestOrder =
    [
        DesigningDataIntensive, IntroductionToAlgorithms, CleanCode, PragmaticProgrammer,
        ConcreteMathematics, DatabaseSystemConcepts, CodeComplete
    ];

    public static async Task SeedAsync(BookAppFactory factory)
    {
        using var scope = factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<BookAppContext>();

        if (await context.Books.AnyAsync())
        {
            return;
        }

        var subjects = new[] { SoftwareEngineering, Databases, Physics, Algorithms, Mathematics }
            .ToDictionary(name => name, name => new Subject { Name = name });
        var authors = new Dictionary<string, Author>();
        var reviewers = Enumerable.Range(1, 4)
            .Select(i => new User { Username = $"seedreader{i}", Email = $"seedreader{i}@test.com", PasswordHash = "seed" })
            .ToList();
        var owner = new User { Username = "seedowner", Email = "seedowner@test.com", PasswordHash = "seed" };

        context.Subjects.AddRange(subjects.Values);
        context.Users.AddRange(reviewers);
        context.Users.Add(owner);
        context.Books.AddRange(
            NewBook(CleanCode, 2008, 1, ["Robert C. Martin"], [SoftwareEngineering], [5, 4], [true]),
            NewBook(PragmaticProgrammer, 1999, 2, ["Andrew Hunt", "David Thomas"], [SoftwareEngineering], [5], [false]),
            NewBook(IntroductionToAlgorithms, 2009, 3,
                ["Thomas H. Cormen", "Charles E. Leiserson", "Ronald L. Rivest", "Clifford Stein"],
                [Algorithms, Mathematics], [5, 4, 5, 4], []),
            NewBook(DatabaseSystemConcepts, null, 7, ["Abraham Silberschatz"], [Databases], [3], [false, true]),
            NewBook(DesigningDataIntensive, 2017, 5, ["Martin Kleppmann"], [Databases, SoftwareEngineering], [3], [true]),
            NewBook(ConcreteMathematics, 1994, 6, ["Ronald L. Graham", "Donald E. Knuth", "Oren Patashnik"], [Mathematics], [], []),
            NewBook(CodeComplete, null, 4, ["Steve McConnell"], [SoftwareEngineering], [], [true]),
            NewBook(LegacySystemsHandbook, 2020, 8, ["Grace Hopper"], [SoftwareEngineering], [5, 5, 5, 5], [true], archived: true));

        await context.SaveChangesAsync();

        Author AuthorNamed(string name)
        {
            if (!authors.TryGetValue(name, out var author))
            {
                author = new Author { Name = name };
                authors[name] = author;
            }

            return author;
        }

        Book NewBook(string title, int? year, int createdDay, string[] authorNames, string[] subjectNames,
            int[] ratings, bool[] copies, bool archived = false)
        {
            var created = new DateTime(2026, 1, createdDay, 0, 0, 0, DateTimeKind.Utc);

            return new Book
            {
                Title = title,
                PublicationYear = year,
                IsArchived = archived,
                CreatedAt = created,
                UpdatedAt = created,
                BookAuthors = authorNames.Select(n => new BookAuthor { Author = AuthorNamed(n) }).ToList(),
                BookSubjects = subjectNames.Select(n => new BookSubject { Subject = subjects[n] }).ToList(),
                Reviews = ratings.Select((rating, i) => new Review { User = reviewers[i], Rating = rating, CreatedAt = created }).ToList(),
                Copies = copies.Select(available => new BookCopy { Owner = owner, IsAvailable = available, CreatedAt = created }).ToList()
            };
        }
    }

    public static async Task<int> SubjectIdAsync(BookAppFactory factory, string name)
    {
        using var scope = factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<BookAppContext>();

        return await context.Subjects.Where(s => s.Name == name).Select(s => s.Id).SingleAsync();
    }

    public static async Task<int> BookIdAsync(BookAppFactory factory, string title)
    {
        using var scope = factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<BookAppContext>();

        return await context.Books.Where(b => b.Title == title).Select(b => b.Id).SingleAsync();
    }
}
