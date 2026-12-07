using BookApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BookApp.DAL.Data;

public static class DevelopmentDataSeeder
{
    public const string DemoPassword = "Demo1234";

    private static readonly (string Username, string FirstName, string LastName)[] DemoUsers =
    [
        ("demo_ana", "Ana", "Demo"),
        ("demo_ivo", "Ivo", "Demo"),
        ("demo_petra", "Petra", "Demo")
    ];

    private static readonly SampleBook[] SampleBooks =
    [
        new("Clean Code", 2008, "9780132350884",
            ["Robert C. Martin"], ["Software Engineering"], [5, 4, 4], [true]),
        new("The Pragmatic Programmer", 2019, "9780135957059",
            ["Andrew Hunt", "David Thomas"], ["Software Engineering"], [5, 5], [false]),
        new("Introduction to Algorithms", 2009, "9780262033848",
            ["Thomas H. Cormen", "Charles E. Leiserson", "Ronald L. Rivest", "Clifford Stein"],
            ["Algorithms and Data Structures", "Mathematics"], [5, 4, 3], [true, false]),
        new("Design Patterns", 1994, "9780201633610",
            ["Erich Gamma", "Richard Helm", "Ralph Johnson", "John Vlissides"],
            ["Software Engineering", "Object-Oriented Programming"], [4, 4], []),
        new("Database System Concepts", 2019, null,
            ["Abraham Silberschatz", "Henry F. Korth", "S. Sudarshan"], ["Databases"], [4], [true]),
        new("Designing Data-Intensive Applications", 2017, "9781449373320",
            ["Martin Kleppmann"], ["Databases", "Distributed Systems"], [5, 5, 4], [true]),
        new("Computer Networking: A Top-Down Approach", 2021, null,
            ["James F. Kurose", "Keith W. Ross"], ["Computer Networks"], [3, 4], [false]),
        new("Operating System Concepts", 2018, null,
            ["Abraham Silberschatz", "Peter B. Galvin", "Greg Gagne"], ["Operating Systems"], [], [true]),
        new("Artificial Intelligence: A Modern Approach", 2020, null,
            ["Stuart Russell", "Peter Norvig"], ["Artificial Intelligence"], [5], []),
        new("Calculus: Early Transcendentals", 2015, null,
            ["James Stewart"], ["Mathematics"], [3], [true]),
        new("Code Complete", null, null,
            ["Steve McConnell"], ["Software Engineering"], [], [true]),
        new("Structure and Interpretation of Computer Programs", 1996, null,
            ["Harold Abelson", "Gerald Jay Sussman"], ["Programming Fundamentals"], [4], [false]),
        new("Visual Basic 6 in 21 Days", 1998, null,
            ["Greg Perry"], ["Programming Fundamentals"], [2], [true], IsArchived: true)
    ];

    public static async Task SeedDevelopmentDataAsync(this IServiceProvider services,
        Func<string, string> hashPassword, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<BookAppContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(DevelopmentDataSeeder));

        try
        {
            if (!context.Database.IsRelational())
            {
                return;
            }

            if ((await context.Database.GetPendingMigrationsAsync(cancellationToken)).Any())
            {
                logger.LogWarning("Sample books were not added because the database has pending migrations. " +
                    "Run 'dotnet ef database update --project BookApp.DAL --startup-project BookApp.API' and restart the API.");
                return;
            }

            if (await context.Books.AnyAsync(cancellationToken))
            {
                return;
            }

            await AddSampleCatalogAsync(context, hashPassword, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Added {BookCount} sample books. Demo users: {Usernames}, password: {Password}",
                SampleBooks.Length, string.Join(", ", DemoUsers.Select(u => u.Username)), DemoPassword);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogWarning(exception, "Sample books could not be added.");
        }
    }

    private static async Task AddSampleCatalogAsync(BookAppContext context, Func<string, string> hashPassword,
        CancellationToken cancellationToken)
    {
        var users = await GetOrCreateDemoUsersAsync(context, hashPassword, cancellationToken);

        var authors = await context.Authors.ToDictionaryAsync(a => a.Name, StringComparer.OrdinalIgnoreCase, cancellationToken);
        var subjects = await context.Subjects.ToDictionaryAsync(s => s.Name, StringComparer.OrdinalIgnoreCase, cancellationToken);

        var now = DateTime.UtcNow;

        for (var i = 0; i < SampleBooks.Length; i++)
        {
            var sample = SampleBooks[i];
            var createdAt = now.AddDays(i - SampleBooks.Length);

            var book = new Book
            {
                Title = sample.Title,
                PublicationYear = sample.PublicationYear,
                Isbn = sample.Isbn,
                IsArchived = sample.IsArchived,
                CreatedAt = createdAt,
                UpdatedAt = createdAt,
                BookAuthors = sample.Authors
                    .Select(name => new BookAuthor { Author = GetOrCreate(authors, name, () => new Author { Name = name }) })
                    .ToList(),
                BookSubjects = sample.Subjects
                    .Select(name => new BookSubject { Subject = GetOrCreate(subjects, name, () => new Subject { Name = name }) })
                    .ToList(),
                Reviews = sample.Ratings
                    .Select((rating, index) => new Review { User = users[index], Rating = rating, CreatedAt = createdAt })
                    .ToList(),
                Copies = sample.Copies
                    .Select((isAvailable, index) => new BookCopy
                    {
                        Owner = users[(i + index) % users.Count],
                        IsAvailable = isAvailable,
                        CreatedAt = createdAt
                    })
                    .ToList()
            };

            context.Books.Add(book);
        }
    }

    private static async Task<List<User>> GetOrCreateDemoUsersAsync(BookAppContext context,
        Func<string, string> hashPassword, CancellationToken cancellationToken)
    {
        var users = new List<User>();
        string? passwordHash = null;

        foreach (var (username, firstName, lastName) in DemoUsers)
        {
            var email = $"{username}@example.com";

            var user = await context.Users.FirstOrDefaultAsync(u => u.Username == username || u.Email == email, cancellationToken);
            if (user == null)
            {
                passwordHash ??= hashPassword(DemoPassword);

                user = new User
                {
                    FirstName = firstName,
                    LastName = lastName,
                    Username = username,
                    Email = email,
                    PasswordHash = passwordHash
                };
                context.Users.Add(user);
            }

            users.Add(user);
        }

        return users;
    }

    private static T GetOrCreate<T>(Dictionary<string, T> existing, string name, Func<T> create)
    {
        if (!existing.TryGetValue(name, out var entity))
        {
            entity = create();
            existing[name] = entity;
        }

        return entity;
    }

    private sealed record SampleBook(
        string Title,
        int? PublicationYear,
        string? Isbn,
        string[] Authors,
        string[] Subjects,
        int[] Ratings,
        bool[] Copies,
        bool IsArchived = false);
}
