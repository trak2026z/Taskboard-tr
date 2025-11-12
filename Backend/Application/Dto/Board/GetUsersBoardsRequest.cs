using System.ComponentModel.DataAnnotations;

namespace Application.Dto.Board
{
    public record GetUsersBoardsRequest
    {
        [Required] public Guid UserId { get; init; }
    }
}
