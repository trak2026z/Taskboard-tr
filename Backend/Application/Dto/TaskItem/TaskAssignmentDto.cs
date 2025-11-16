namespace Application.Dto.TaskItem
{
    public record TaskAssignmentDto
    {
        public Guid Id { get; init; }
        public Guid TaskId { get; init; }
        public Guid UserId { get; init; }
    }
}
