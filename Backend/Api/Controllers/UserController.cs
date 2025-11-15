using Application.Common.Extensions;
using Application.Common.Interfaces;
using Application.Dto.User;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : Controller
    {
        private readonly IUserRepository _userRepository;

        public UserController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpGet("search-users")]
        [EndpointDescription("Searches for users by username or email.")]
        [ProducesResponseType(typeof(SearchUsersResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<UserDto>> SearchUsers([FromQuery] SearchUsersRequest request)
        {
            try
            {
                List<User> users = await _userRepository.GetUsersAsync(request.SearchTerm);
                return Ok(users.Select(u => u.ToDto()));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}
