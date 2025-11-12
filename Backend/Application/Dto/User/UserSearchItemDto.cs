namespace Application.Dto.User
{
    public record UserSearchItemDto
    {
        public Guid Id { get; init; }
        public string Username { get; init; } = default!;
        public string Email { get; init; } = default!;
    }
}
