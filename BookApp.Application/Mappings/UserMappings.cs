using BookApp.Contracts;
using BookApp.Domain.Entities;

namespace BookApp.Application.Mappings;

public static class UserMappings
{
    public static UserResponse ToResponse(this User user) => new()
    {
        Id = user.Id,
        Username = user.Username,
        Email = user.Email,
        Role = user.Role.ToString()
    };
}
