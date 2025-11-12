using System.ComponentModel.DataAnnotations;

namespace Application.Dto.Board
{
    public record DeleteBoardRequest
    {
        [Required] public Guid BoardId { get; init; }
    }
}
