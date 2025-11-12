namespace Domain.Entities
{
    public class TaskAssignment
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid TaskItemId { get; set; }

        public User User { get; set; } = null!;
        public TaskItem TaskItem { get; set; } = null!;
    }
}
