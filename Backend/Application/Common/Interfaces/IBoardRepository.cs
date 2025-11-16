using Domain.Entities;

namespace Application.Common.Interfaces
{
    public interface IBoardRepository
    {
        Task<List<Board>> GetUsersBoardsAsync(Guid userId);
        Task<Board?> GetByIdAsync(Guid id);
        Task<Board> AddAsync(Board board);
        Task<bool> DeleteAsync(Guid boardId);
        Task<Board?> UpdateAsync(Guid boardId, string newTitle, string newDescription);
        Task<bool> AddMemberToBoardAsync(Guid boardId, Guid userId);
        Task<bool> RemoveMemberFromBoardAsync(Guid boardId, Guid userId);
        Task<bool> CheckIfOwnerAsync(Guid userId, Guid boardId);
    }
}
