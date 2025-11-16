using Application.Dto.TaskItem;
using Domain.Entities;

namespace Application.Common.Extensions
{
    public static class TaskMappings
    {
        public static TaskItemDto ToDto(this TaskItem task)
            => new()
            {
                Id = task.Id,
                BoardId = task.BoardId,
                ColumnId = task.ColumnId,
                CreatedById = task.CreatedById,
                Title = task.Title,
                Description = task.Description,
                DueDate = task.DueDate,
                CreatedAt = task.CreatedAt,
                UpdatedAt = task.UpdatedAt,
                AssignedUsers = task.Assignments.Select(a => a.UserId).ToList()
            };
    }
}
