using System.ComponentModel.DataAnnotations;

namespace Application.Dto.TaskItem
{
    public record AddTaskRequest
    {
        [Required] public string Title { get; init; } = default!;
        public string? Description { get; init; }
        public DateTime? DueDate { get; init; }
    }
}
