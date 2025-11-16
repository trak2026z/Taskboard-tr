namespace Application.Dto.Column
{
    public record AddColumnRequest
    {
        public string Name { get; init; } = default!;
        public int Position { get; init; }
    }
}
