using Application.Dto.User;
using Domain.Entities;

namespace Application.Common.Extensions
{
    public static class UserMappings
    {
        public static UserDto ToDto(this User user)
        => new()
        {
            Id = user.Id,
            Email = user.Email,
            Username = user.Username
        };
    }
}
