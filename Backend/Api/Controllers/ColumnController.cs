using Application.Common.Extensions;
using Application.Common.Interfaces;
using Application.Dto.Column;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ColumnController : ControllerBase
    {
        private readonly IColumnRepository _columnRepository;
        private readonly IBoardRepository _boardRepository;

        public ColumnController(IColumnRepository columnRepository, IBoardRepository boardRepository)
        {
            _columnRepository = columnRepository;
            _boardRepository = boardRepository;
        }

        [HttpGet("board/{boardId:guid}")]
        [EndpointDescription("Gets all columns for the specified board.")]
        [ProducesResponseType(typeof(List<ColumnDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<List<ColumnDto>>> GetBoardColumns(Guid boardId)
        {
            List<Column> columns = await _columnRepository.GetBoardColumnsAsync(boardId);
            return Ok(columns.Select(c => c.ToDto()).ToList());
        }

        [HttpGet("{columnId:guid}")]
        [EndpointDescription("Gets a column by its identifier.")]
        [ProducesResponseType(typeof(ColumnDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<ColumnDto>> GetColumnById(Guid columnId)
        {
            Column? column = await _columnRepository.GetColumnByIdAsync(columnId);
            if (column == null) return NotFound();

            return Ok(column.ToDto());
        }

        [HttpPost("board/{boardId:guid}")]
        [EndpointDescription("Creates a new column in the specified board.")]
        [ProducesResponseType(typeof(ColumnDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<ColumnDto>> AddColumn(Guid boardId, [FromBody] AddColumnRequest request)
        {
            bool isOwner = await _boardRepository.CheckIfOwnerAsync(GetUserId(), boardId);
            if (!isOwner)
                return Unauthorized();

            Column column = new()
            {
                Id = Guid.NewGuid(),
                BoardId = boardId,
                Name = request.Name,
                Position = request.Position
            };

            Column created = await _columnRepository.AddAsync(column);
            return CreatedAtAction(nameof(GetColumnById), new { boardId, columnId = created.Id }, created.ToDto());
        }

        [HttpPut("{columnId:guid}")]
        [EndpointDescription("Updates an existing column in the specified board.")]
        [ProducesResponseType(typeof(ColumnDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<ColumnDto>> UpdateColumn(Guid columnId, [FromBody] UpdateColumnRequest request)
        {
            bool isOwner = await _boardRepository.CheckIfOwnerAsync(GetUserId(), request.BoardId);
            if (!isOwner)
                return Unauthorized();

            Column? updated = await _columnRepository.UpdateAsync(columnId, request.Name, request.Position);
            if (updated == null) return NotFound();

            return Ok(updated.ToDto());
        }

        [HttpDelete("{columnId:guid}")]
        [EndpointDescription("Deletes a column from the specified board.")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult> DeleteColumn(Guid columnId)
        {
            Column? column = await _columnRepository.GetColumnByIdAsync(columnId);
            if (column == null) return NotFound();

            bool isOwner = await _boardRepository.CheckIfOwnerAsync(GetUserId(), column.BoardId);
            if (!isOwner) return Unauthorized();

            bool deleted = await _columnRepository.DeleteAsync(columnId);
            if (!deleted) return NotFound();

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
