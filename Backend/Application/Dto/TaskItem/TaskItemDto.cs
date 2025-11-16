namespace Application.Dto.TaskItem
{
    public record TaskItemDto
    {
        public Guid Id { get; init; }
        public Guid BoardId { get; init; }
        public Guid ColumnId { get; init; }
        public Guid CreatedById { get; init; }

        public string Title { get; init; } = default!;
        public string? Description { get; init; }
        public DateTime? DueDate { get; init; }
        public DateTime CreatedAt { get; init; }
        public DateTime? UpdatedAt { get; init; }

        public List<Guid> AssignedUsers { get; init; } = new();
    }
}
