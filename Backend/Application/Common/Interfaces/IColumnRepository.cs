using Domain.Entities;

namespace Application.Common.Interfaces
{
    public interface IColumnRepository
    {
        Task<Column?> GetColumnByIdAsync(Guid columnId);
        Task<List<Column>> GetBoardColumnsAsync(Guid boardId);
        Task<Column> AddAsync(Column column);
        Task<Column?> UpdateAsync(Guid columnId, string newName, int newPosition);
        Task<bool> DeleteAsync(Guid columnId);
    }
}
