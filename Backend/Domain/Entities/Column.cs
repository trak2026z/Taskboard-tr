namespace Domain.Entities
{
    public class Column
    {
        public Guid Id { get; set; }
        public Guid BoardId { get; set; }
        public string Name { get; set; } = null!;
        public int Position { get; set; }

        public Board Board { get; set; } = null!;
        public ICollection<TaskItem> TaskItems { get; set; } = new List<TaskItem>();
    }
}
