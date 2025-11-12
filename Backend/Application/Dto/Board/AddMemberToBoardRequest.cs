using System.ComponentModel.DataAnnotations;

namespace Application.Dto.Board
{
    public record AddMemberToBoardRequest
    {
        [Required]
        public Guid BoardId { get; init; }

        [Required]
        public Guid NewMemberId { get; init; }
    }
}
