namespace Application.Dto.Column
{
    public record UpdateColumnRequest
    {
        public string Name { get; init; } = default!;
        public int Position { get; init; }
    }
}
