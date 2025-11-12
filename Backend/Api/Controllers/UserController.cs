using Application.Dto.User;
using Application.Features.User;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : Controller
    {
        private readonly ISearchUsersHandler _searchUsersHandler;

        public UserController(ISearchUsersHandler searchUsersHandler)
        {
            _searchUsersHandler = searchUsersHandler;
        }

        [HttpGet("search-users")]
        [EndpointDescription("Searches for users by username or email.")]
        [ProducesResponseType(typeof(SearchUsersResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> SearchUsers([FromQuery] SearchUsersRequest request)
        {
            try
            {
                return Ok(await _searchUsersHandler.HandleAsync(request));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}
