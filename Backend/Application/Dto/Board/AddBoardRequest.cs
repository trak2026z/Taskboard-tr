using System.ComponentModel.DataAnnotations;

namespace Application.Dto.Board
{
    public record AddBoardRequest
    {
        [Required]
        public string Title { get; init; } = default!;

        public string Description { get; init; } = default!;
    }
}
