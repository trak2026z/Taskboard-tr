using System.ComponentModel.DataAnnotations;

namespace Application.Dto.Board
{
    public record AddBoardRequest
    {
        [Required]
        public string Title { get; init; } = default!;

        [Required]
        public string Description { get; init; } = default!;

        [Required]
        public Guid OwnerId { get; init; }
    }
}
