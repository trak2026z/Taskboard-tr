using Domain.Entities;

namespace Application.Common.Interfaces
{
    public interface IBoardRepository
    {
        Task<List<Board>> GetUsersBoardsAsync(Guid userId);
        Task<Board?> GetByIdAsync(Guid id);
        Task<Board> AddAsync(Board board);
        Task<bool> DeleteAsync(Guid boardId);
        Task<Board?> UpdateAsync(Board board);
        Task<bool> AddMemberToBoard(Guid boardId, Guid userId);
        Task<bool> RemoveMemberFromBoard(Guid boardId, Guid userId);
    }
}
