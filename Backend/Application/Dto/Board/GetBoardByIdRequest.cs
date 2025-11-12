using System.ComponentModel.DataAnnotations;

namespace Application.Dto.Board
{
    public record GetBoardByIdRequest
    {
        [Required] public Guid Id { get; init; }
    }
}
