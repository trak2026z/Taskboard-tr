using Application.Dto.User;

namespace Application.Features.User
{
    public interface ISearchUsersHandler
    {
        Task<SearchUsersResponse> HandleAsync(SearchUsersRequest request);
    }
}