using Application.Common.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDbContext _context;

        public TaskRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<TaskItem> AddAsync(TaskItem taskItem)
        {
            await _context.Tasks.AddAsync(taskItem);
            await _context.SaveChangesAsync();

            return taskItem;
        }

        public async Task<TaskAssignment?> AssignUserToTask(Guid taskItemId, Guid userId)
        {
            bool taskExists = await _context.Tasks.AnyAsync(t => t.Id == taskItemId);
            bool userExists = await _context.Users.AnyAsync(u => u.Id == userId);

            if (!taskExists || !userExists)
                return null;

            TaskAssignment? assignment = await _context.TaskAssignments.FirstOrDefaultAsync(ta => ta.TaskItemId == taskItemId && ta.UserId == userId);

            if (assignment != null)
                return assignment;

            assignment = new TaskAssignment
            {
                Id = Guid.NewGuid(),
                TaskItemId = taskItemId,
                UserId = userId
            };

            await _context.TaskAssignments.AddAsync(assignment);
            await _context.SaveChangesAsync();

            return assignment;
        }

        public async Task<bool> DeleteAsync(Guid taskItemId)
        {
            TaskItem? task = await _context.Tasks.Include(t => t.Assignments).FirstOrDefaultAsync(t => t.Id == taskItemId);

            if (task == null)
                return false;

            _context.TaskAssignments.RemoveRange(task.Assignments);
            _context.Tasks.Remove(task);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<TaskItem?> GetByIdAsync(Guid id)
        {
            TaskItem? task = await _context.Tasks
                .AsNoTracking()
                .Include(t => t.Board)
                .Include(t => t.Column)
                .Include(t => t.CreatedBy)
                .Include(t => t.Category)
                .Include(t => t.Assignments)
                .ThenInclude(ta => ta.User)
                .FirstOrDefaultAsync(t => t.Id == id);

            return task;
        }

        public async Task<List<TaskItem>> GetColumnTaskItems(Guid columnId)
        {
            List<TaskItem> tasks = await _context.Tasks
                .AsNoTracking()
                .Include(t => t.Board)
                .Include(t => t.Column)
                .Include(t => t.CreatedBy)
                .Include(t => t.Category)
                .Include(t => t.Assignments)
                .ThenInclude(ta => ta.User)
                .Where(t => t.ColumnId == columnId).ToListAsync();

            return tasks;
        }

        public async Task<bool> MoveToColumn(Guid taskItemId, Guid newColumnId)
        {
            TaskItem? task = await _context.Tasks
                .Include(t => t.Column)
                .FirstOrDefaultAsync(t => t.Id == taskItemId);

            if (task == null)
                return false;

            task.ColumnId = newColumnId;
            task.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UnassignUserFromTask(Guid taskItemId, Guid userId)
        {
            TaskAssignment? assignment = await _context.TaskAssignments.FirstOrDefaultAsync(ta => ta.TaskItemId == taskItemId && ta.UserId == userId);

            if (assignment == null)
                return false;

            _context.TaskAssignments.Remove(assignment);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<TaskItem?> UpdateAsync(TaskItem updatedItem)
        {
            TaskItem? task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == updatedItem.Id);

            if (task == null)
                return null;

            if (!string.IsNullOrWhiteSpace(updatedItem.Title))
                task.Title = updatedItem.Title;

            task.Description = updatedItem.Description;
            task.DueDate = updatedItem.DueDate;
            task.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return task;
        }
    }
}
