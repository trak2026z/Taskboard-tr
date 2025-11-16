using System.ComponentModel.DataAnnotations;

namespace Application.Dto.TaskItem
{
    public record UpdateTaskRequest
    {
        [Required] public string Title { get; init; } = default!;
        public string? Description { get; init; }
        public DateTime? DueDate { get; init; }
    }
}
