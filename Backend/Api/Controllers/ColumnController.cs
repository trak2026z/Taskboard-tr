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
    [Route("api/boards/{boardId:guid}/columns")]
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

        [HttpGet]
        public async Task<ActionResult<List<ColumnDto>>> GetBoardColumns(Guid boardId)
        {
            List<Column> columns = await _columnRepository.GetBoardColumnsAsync(boardId);
            return Ok(columns.Select(c => c.ToDto()).ToList());
        }

        [HttpGet("{columnId:guid}")]
        public async Task<ActionResult<ColumnDto>> GetColumnById(Guid columnId)
        {
            Column? column = await _columnRepository.GetColumnByIdAsync(columnId);
            if (column == null) return NotFound();

            return Ok(column.ToDto());
        }

        [HttpPost]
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
        public async Task<ActionResult<ColumnDto>> UpdateColumn(Guid boardId, Guid columnId, [FromBody] UpdateColumnRequest request)
        {
            bool isOwner = await _boardRepository.CheckIfOwnerAsync(GetUserId(), boardId);
            if (!isOwner)
                return Unauthorized();

            Column? updated = await _columnRepository.UpdateAsync(columnId, request.Name, request.Position);
            if (updated == null) return NotFound();

            return Ok(updated.ToDto());
        }

        [HttpDelete("{columnId:guid}")]
        public async Task<ActionResult> DeleteColumn(Guid boardId, Guid columnId)
        {
            bool isOwner = await _boardRepository.CheckIfOwnerAsync(GetUserId(), boardId);
            if (!isOwner)
                return Unauthorized();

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
