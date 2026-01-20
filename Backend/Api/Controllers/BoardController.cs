using Application.Common.Extensions;
using Application.Common.Interfaces;
using Application.Dto.Board;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BoardController : ControllerBase
    {
        private readonly IBoardRepository _boardRepository;
        private readonly IUserRepository _userRepository;

        public BoardController(IBoardRepository boardRepository, IUserRepository userRepository)
        {
            _boardRepository = boardRepository;
            _userRepository = userRepository;
        }

        [HttpGet]
        [EndpointDescription("Get all boards owned by or shared with the current user.")]
        [ProducesResponseType(typeof(List<BoardDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<List<BoardDto>>> GetUserBoards()
        {
            Guid userId = GetUserId();
            List<Board> boards = await _boardRepository.GetUsersBoardsAsync(userId);

            return Ok(boards.Select(b => b.ToDto()).ToList());
        }

        [HttpGet("{boardId:guid}")]
        [EndpointDescription("Get a board by its unique identifier.")]
        [ProducesResponseType(typeof(BoardDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<BoardDto>> GetById(Guid boardId)
        {
            //bool isOwner = await _boardRepository.CheckIfOwnerAsync(GetUserId(), boardId);
            //if (!isOwner)
            //    return Unauthorized();

            Board? board = await _boardRepository.GetByIdAsync(boardId);
            if (board == null)
                return NotFound();

            return Ok(board.ToDto());
        }

        [HttpPost]
        [EndpointDescription("Create a new board for the current user.")]
        [ProducesResponseType(typeof(BoardDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<BoardDto>> Create(AddBoardRequest req)
        {
            Guid userId = GetUserId();
            User? user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
                return Unauthorized();

            Board newBoard = new()
            {
                Id = Guid.NewGuid(),
                OwnerId = user.Id,
                Title = req.Title,
                Description = req.Description,
                CreatedAt = DateTime.UtcNow,
            };

            Board addedBoard = await _boardRepository.AddAsync(newBoard);

            return CreatedAtAction(nameof(GetById), new { boardId = newBoard.Id }, addedBoard.ToDto());
        }

        [HttpPut("{boardId:guid}")]
        [EndpointDescription("Update the title and description of an existing board.")]
        [ProducesResponseType(typeof(BoardDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<BoardDto>> Update(Guid boardId, UpdateBoardRequest req)
        {
            bool isOwner = await _boardRepository.CheckIfOwnerAsync(GetUserId(), boardId);
            if (!isOwner)
                return Unauthorized();

            Board? updatedBoard = await _boardRepository.UpdateAsync(boardId, req.Title, req.Description);
            if (updatedBoard == null)
                return NotFound();

            return Ok(updatedBoard.ToDto());
        }

        [HttpDelete("{boardId:guid}")]
        [EndpointDescription("Delete a board by its unique identifier.")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult> Delete(Guid boardId)
        {
            bool isOwner = await _boardRepository.CheckIfOwnerAsync(GetUserId(), boardId);
            if (!isOwner)
                return Unauthorized();

            bool success = await _boardRepository.DeleteAsync(boardId);

            if (!success)
                return NotFound();

            return NoContent();
        }

        [HttpPost("{boardId:guid}/members/{userId:guid}")]
        [EndpointDescription("Add a user as a member to the specified board.")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult> AddMember(Guid boardId, Guid userId)
        {
            bool isOwner = await _boardRepository.CheckIfOwnerAsync(GetUserId(), boardId);
            if (!isOwner)
                return Unauthorized();

            bool success = await _boardRepository.AddMemberToBoardAsync(boardId, userId);

            if (!success)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{boardId:guid}/members/{userId:guid}")]
        [EndpointDescription("Remove a user from the members of the specified board.")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult> RemoveMember(Guid boardId, Guid userId)
        {
            bool isOwner = await _boardRepository.CheckIfOwnerAsync(GetUserId(), boardId);
            if (!isOwner)
                return Unauthorized();

            bool success = await _boardRepository.RemoveMemberFromBoardAsync(boardId, userId);

            if (!success)
                return NotFound();

            return NoContent();
        }

        private Guid GetUserId()
        {
            Claim? claim = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)
                           ?? User.FindFirst(ClaimTypes.NameIdentifier);

            if (claim is null || !Guid.TryParse(claim.Value, out Guid userId))
                throw new UnauthorizedAccessException("Invalid or missing user identifier claim.");

            return userId;
        }
    }
}
