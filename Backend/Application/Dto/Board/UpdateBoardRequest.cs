using System.ComponentModel.DataAnnotations;

namespace Application.Dto.Board
{
    public record UpdateBoardRequest
    {
        [Required, MinLength(1), MaxLength(100)]
        public string Title { get; init; } = default!;

        [MaxLength(500)]
        public string Description { get; init; } = default!;
    }
}
