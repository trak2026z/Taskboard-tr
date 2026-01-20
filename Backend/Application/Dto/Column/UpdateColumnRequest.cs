using System.ComponentModel.DataAnnotations;

namespace Application.Dto.Column
{
    public record UpdateColumnRequest
    {
        [Required] public Guid BoardId { get; init; }
        public string Name { get; init; } = default!;
        public int Position { get; init; }
    }
}
