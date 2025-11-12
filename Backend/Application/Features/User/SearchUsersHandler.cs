using Application.Common.Interfaces;
using Application.Dto.User;

namespace Application.Features.User
{
    public class SearchUsersHandler : ISearchUsersHandler
    {
        private readonly IUserRepository _userRepository;

        public SearchUsersHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<SearchUsersResponse> HandleAsync(SearchUsersRequest request)
        {
            List<Domain.Entities.User> users = await _userRepository.GetUsersAsync(request.SearchTerm);
            List<UserSearchItemDto> userDtos = users.Select(user => new UserSearchItemDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email
            }).ToList();

            return new SearchUsersResponse { Users = userDtos };
        }
    }
}
