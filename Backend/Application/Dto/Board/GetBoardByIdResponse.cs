namespace Application.Dto.Board
{
    public record GetBoardByIdResponse
    {
        public Guid Id { get; init; }
        public Guid OwnerId { get; init; }
        public string Title { get; init; } = default!;
        public string Description { get; init; } = default!;
        public DateTime CreatedAt { get; init; }
        public DateTime? UpdatedAt { get; init; }
    }
}
