namespace Application.Dto.User
{
    public record UserDto
    {
        public Guid Id { get; init; }
        public string Username { get; init; } = default!;
        public string Email { get; init; } = default!;
    }
}
