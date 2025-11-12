using System.ComponentModel.DataAnnotations;

namespace Application.Dto.Board
{
    public record RemoveMemberFromBoardRequest
    {
        [Required]
        public Guid BoardId { get; init; }

        [Required]
        public Guid UserId { get; init; }
    }
}
