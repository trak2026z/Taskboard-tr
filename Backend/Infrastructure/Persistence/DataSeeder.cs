using Application.Common.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Persistence
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(AppDbContext db, IPasswordHasher passwordHasher, ILogger logger, CancellationToken ct = default)
        {
            // If there are any users, assume DB is seeded
            if (await db.Users.AnyAsync(ct))
            {
                logger.LogInformation("Database already seeded - skipping seeding.");
                return;
            }

            logger.LogInformation("Seeding database with initial data...");

            DateTime now = DateTime.UtcNow;

            // Users
            User owner = new()
            {
                Id = Guid.NewGuid(),
                Username = "owner",
                Email = "owner@example.com",
                PasswordHash = passwordHasher.HashPassword("Pass123$"),
                CreatedAt = now
            };

            User member = new()
            {
                Id = Guid.NewGuid(),
                Username = "member",
                Email = "member@example.com",
                PasswordHash = passwordHasher.HashPassword("Pass123$"),
                CreatedAt = now
            };

            db.Users.AddRange(owner, member);

            // Board
            Board board = new()
            {
                Id = Guid.NewGuid(),
                OwnerId = owner.Id,
                Owner = owner,
                Title = "Demo Board",
                Description = "Sample board seeded for development.",
                CreatedAt = now
            };

            // Add member to board
            board.Members.Add(member);

            // Columns
            Column todo = new()
            {
                Id = Guid.NewGuid(),
                Board = board,
                Name = "To Do",
                Position = 1
            };
            Column inProgress = new()
            {
                Id = Guid.NewGuid(),
                Board = board,
                Name = "In Progress",
                Position = 2
            };
            Column done = new()
            {
                Id = Guid.NewGuid(),
                Board = board,
                Name = "Done",
                Position = 3
            };

            board.Columns.Add(todo);
            board.Columns.Add(inProgress);
            board.Columns.Add(done);

            // Categories
            Category general = new()
            {
                Id = Guid.NewGuid(),
                Board = board,
                Name = "General"
            };
            Category bug = new()
            {
                Id = Guid.NewGuid(),
                Board = board,
                Name = "Bug"
            };

            board.Categories.Add(general);
            board.Categories.Add(bug);

            // Tasks
            TaskItem welcomeTask = new()
            {
                Id = Guid.NewGuid(),
                Board = board,
                Column = todo,
                CreatedBy = owner,
                Title = "Welcome to Taskboard",
                Description = "This is a seeded task.",
                Category = general,
                CreatedAt = now
            };

            board.TaskItems.Add(welcomeTask);

            // Assignment
            TaskAssignment assignment = new()
            {
                Id = Guid.NewGuid(),
                User = member,
                TaskItem = welcomeTask
            };

            welcomeTask.Assignments.Add(assignment);

            await db.Boards.AddAsync(board, ct);
            await db.TaskAssignments.AddAsync(assignment, ct);

            await db.SaveChangesAsync(ct);
            logger.LogInformation("Database seeding completed.");
        }
    }
}
