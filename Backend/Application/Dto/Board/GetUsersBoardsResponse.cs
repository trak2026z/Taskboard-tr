namespace Application.Dto.Board
{
    public record GetUsersBoardsResponse
    {
        public List<Domain.Entities.Board> Boards { get; init; } = new();
    }
}
