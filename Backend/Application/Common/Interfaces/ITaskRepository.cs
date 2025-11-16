using Domain.Entities;

namespace Application.Common.Interfaces
{
    public interface ITaskRepository
    {
        Task<List<TaskItem>> GetColumnTaskItems(Guid columnId);
        Task<TaskItem?> GetByIdAsync(Guid id);
        Task<TaskItem> AddAsync(TaskItem taskItem);
        Task<TaskItem?> UpdateAsync(TaskItem updatedItem);
        Task<bool> DeleteAsync(Guid taskItemId);
        Task<bool> MoveToColumn(Guid taskItemId, Guid newColumnId);
        Task<TaskAssignment?> AssignUserToTask(Guid taskItemId, Guid userId);
        Task<bool> UnassignUserFromTask(Guid taskItemId, Guid userId);
    }
}
