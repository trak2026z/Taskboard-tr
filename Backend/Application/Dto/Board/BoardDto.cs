using Application.Dto.User;

namespace Application.Dto.Board
{
    public record BoardDto
    {
        public Guid Id { get; init; }
        public UserDto Owner { get; init; } = null!;
        public string Title { get; init; } = default!;
        public string Description { get; init; } = default!;
        public List<UserDto> Members { get; init; } = new();

    }
}
