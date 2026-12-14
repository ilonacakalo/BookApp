using BookApp.Application.Security;
using BookApp.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BookApp.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<IPasswordService, BCryptPasswordService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IBookSearchService, BookSearchService>();
        services.AddScoped<IBookDetailsService, BookDetailsService>();
        services.AddScoped<ISubjectService, SubjectService>();
        services.AddScoped<IReadingListService, ReadingListService>();

        return services;
    }
}
