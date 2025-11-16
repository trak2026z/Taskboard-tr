using System.ComponentModel.DataAnnotations;

namespace Application.Dto.TaskItem
{
    public record MoveTaskRequest
    {
        [Required] public Guid NewColumnId { get; init; }
    }
}
