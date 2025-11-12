namespace Application.Dto.User
{
    public record SearchUsersRequest
    {
        public string SearchTerm { get; init; } = default!;
    }
}
