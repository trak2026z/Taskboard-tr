namespace Application.Dto.User
{
    public record SearchUsersResponse
    {
        public List<UserDto> Users { get; init; } = new();
    }
}
