using Application.Common.Interfaces;
using Domain.Entities;

namespace Infrastructure.Repositories
{
    public class BoardRepository : IBoardRepository
    {
        public Task<Board> AddAsync(Board board)
        {
            throw new NotImplementedException();
        }

        public Task<bool> AddMemberToBoard(Guid boardId, Guid userId)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(Guid boardId)
        {
            throw new NotImplementedException();
        }

        public Task<Board?> GetByIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<List<Board>> GetUsersBoardsAsync(Guid userId)
        {
            throw new NotImplementedException();
        }

        public Task<bool> RemoveMemberFromBoard(Guid boardId, Guid userId)
        {
            throw new NotImplementedException();
        }

        public Task<Board?> UpdateAsync(Board board)
        {
            throw new NotImplementedException();
        }
    }
}
