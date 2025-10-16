namespace Domain.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public int BoardId { get; set; }
        public string Name { get; set; } = null!;

        public Board Board { get; set; } = null!;
        public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    }
}
