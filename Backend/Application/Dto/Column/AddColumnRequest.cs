using System.ComponentModel.DataAnnotations;

namespace Application.Dto.Column
{
    public record AddColumnRequest
    {
        [Required] public string Name { get; init; } = default!;
        [Required] public int Position { get; init; }
    }
}
