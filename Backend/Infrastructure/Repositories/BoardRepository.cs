using Application.Common.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class BoardRepository : IBoardRepository
    {
        private readonly AppDbContext _context;

        public BoardRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Board> AddAsync(Board board)
        {
            await _context.Boards.AddAsync(board);
            await _context.SaveChangesAsync();

            Board? createdBoard = await _context.Boards
                .Include(b => b.Members)
                .Include(b => b.Columns)
                .Include(b => b.Categories)
                .Include(b => b.TaskItems)
                .Include(b => b.Owner)
                .FirstOrDefaultAsync(b => b.Id == board.Id); // load navigation properties

            return createdBoard!;
        }

        public async Task<bool> AddMemberToBoard(Guid boardId, Guid userId)
        {
            Board? board = await _context.Boards
                .Include(b => b.Members)
                .FirstOrDefaultAsync(b => b.Id == boardId);
            if (board == null)
                return false;

            User? user = await _context.Users.FindAsync(userId);
            if (user == null)
                return false;

            if (board.Members.Any(m => m.Id == userId))
                return true;

            board.Members.Add(user);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(Guid boardId)
        {
            int result = await _context.Boards
                .Where(b => b.Id == boardId)
                .ExecuteDeleteAsync();

            return result > 0;
        }

        public async Task<Board?> GetByIdAsync(Guid id)
        {
            return await _context.Boards
                .AsNoTracking()
                .Include(b => b.Members)
                .Include(b => b.Columns)
                .Include(b => b.Categories)
                .Include(b => b.TaskItems)
                .Include(b => b.Owner)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<List<Board>> GetUsersBoardsAsync(Guid userId)
        {
            return await _context.Boards
                .Where(b => b.OwnerId == userId || b.Members.Any(m => m.Id == userId))
                .Include(b => b.Members)
                .Include(b => b.Columns)
                .Include(b => b.Categories)
                .Include(b => b.Owner)
                .Include(b => b.TaskItems)
                .ToListAsync();
        }

        public async Task<bool> RemoveMemberFromBoard(Guid boardId, Guid userId)
        {
            Board? board = await _context.Boards
                .Include(b => b.Members)
                .FirstOrDefaultAsync(b => b.Id == boardId);
            if (board == null)
                return false;

            User? member = board.Members.FirstOrDefault(m => m.Id == userId);
            if (member == null)
                return false;

            board.Members.Remove(member);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Board?> UpdateAsync(Guid boardId, string newTitle, string newDescription)
        {
            Board? existingBoard = await _context.Boards
                .Include(b => b.Members)
                .Include(b => b.Columns)
                .Include(b => b.Categories)
                .Include(b => b.TaskItems)
                .Include(b => b.Owner)
                .FirstOrDefaultAsync(b => b.Id == boardId);

            if (existingBoard == null)
                return null;

            if (!string.IsNullOrEmpty(newTitle))
                existingBoard.Title = newTitle;

            if (!string.IsNullOrEmpty(newDescription))
                existingBoard.Description = newDescription;

            existingBoard.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existingBoard;
        }

        public async Task<bool> CheckIfOwner(Guid userId, Guid boardId)
        {
            Board? board = await _context.Boards
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == boardId);

            if (board == null)
                return false;

            return board.OwnerId == userId;
        }
    }
}
