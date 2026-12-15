using BookApp.DAL.Data;
using BookApp.DAL.Repositories;
using BookApp.DAL.Search.Filters;
using BookApp.DAL.Search.Sorting;
using BookApp.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BookApp.DAL;

public static class DependencyInjection
{
    public static IServiceCollection AddDataAccess(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<BookAppContext>(options => options.UseSqlServer(connectionString));

        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IBookSearchRepository, BookSearchRepository>();
        services.AddScoped<BookDetailsRepository>();
        services.AddScoped<IBookDetailsRepository>(sp => new LoggingBookDetailsRepository(
            sp.GetRequiredService<BookDetailsRepository>(),
            sp.GetRequiredService<ILogger<LoggingBookDetailsRepository>>()));
        services.AddScoped<ISubjectReadRepository, SubjectReadRepository>();
        services.AddScoped<IReadingListRepository, ReadingListRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddSingleton<IBookSearchFilter, TextSearchFilter>();
        services.AddSingleton<IBookSearchFilter, SubjectFilter>();
        services.AddSingleton<IBookSearchFilter, AvailabilityFilter>();

        services.AddSingleton<IBookSortStrategy, TitleSortStrategy>();
        services.AddSingleton<IBookSortStrategy, RatingSortStrategy>();
        services.AddSingleton<IBookSortStrategy, NewestSortStrategy>();

        return services;
    }
}
