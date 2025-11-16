using Application.Common.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class ColumnRepository : IColumnRepository
    {
        private readonly AppDbContext _context;

        public ColumnRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Column> AddAsync(Column column)
        {
            await _context.Columns.AddAsync(column);
            await _context.SaveChangesAsync();

            Column reloaded = await GetColumnByIdAsync(column.Id)
                ?? throw new Exception("Failed to load the created column.");

            return reloaded;
        }

        public async Task<bool> DeleteAsync(Guid columnId)
        {
            int result = await _context.Columns
                .Where(c => c.Id == columnId)
                .ExecuteDeleteAsync();

            return result > 0;
        }

        public Task<List<Column>> GetBoardColumnsAsync(Guid boardId)
        {
            return _context.Columns
                .Where(c => c.BoardId == boardId)
                .Include(c => c.TaskItems)
                .Include(c => c.Board)
                .ToListAsync();
        }

        public async Task<Column?> GetColumnByIdAsync(Guid columnId)
        {
            return await _context.Columns
                .Include(c => c.TaskItems)
                .Include(c => c.Board)
                .FirstOrDefaultAsync(c => c.Id == columnId);
        }

        public async Task<Column?> UpdateAsync(Guid columnId, string newName, int newPosition)
        {
            Column? existingColumn = await GetColumnByIdAsync(columnId);

            if (existingColumn == null)
                return null;

            if (existingColumn.Name != newName && string.IsNullOrEmpty(newName) == false)
                existingColumn.Name = newName;

            if (existingColumn.Position != newPosition)
                existingColumn.Position = newPosition;

            await _context.SaveChangesAsync();
            return existingColumn;
        }
    }
}
