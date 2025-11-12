namespace Domain.Entities
{
    public class TaskItem
    {
        public Guid Id { get; set; }
        public Guid BoardId { get; set; }
        public Guid ColumnId { get; set; }
        public Guid CreatedById { get; set; }
        public Guid? CategoryId { get; set; }

        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public Board Board { get; set; } = null!;
        public Column Column { get; set; } = null!;
        public User CreatedBy { get; set; } = null!;
        public Category? Category { get; set; }

        public ICollection<TaskAssignment> Assignments { get; set; } = new List<TaskAssignment>();
    }
}
