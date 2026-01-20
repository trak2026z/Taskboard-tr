using System.ComponentModel.DataAnnotations;

namespace Application.Dto.TaskItem
{
    public record AddTaskRequest
    {
        [Required] public string Title { get; init; } = default!;
        [Required] public Guid BoardId { get; init; }
        [Required] public Guid ColumnId { get; init; }
        public string? Description { get; init; }
        public DateTime? DueDate { get; init; }
    }
}
