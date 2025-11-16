namespace Application.Dto.Column
{
    public record ColumnDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public int Position { get; set; }
    }
}
