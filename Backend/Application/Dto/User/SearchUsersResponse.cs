namespace Application.Dto.User
{
    public record SearchUsersResponse
    {
        public List<UserSearchItemDto> Users { get; init; } = new();
    }
}
