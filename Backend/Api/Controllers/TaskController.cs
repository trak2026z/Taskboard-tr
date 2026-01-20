using Application.Common.Extensions;
using Application.Common.Interfaces;
using Application.Dto.TaskItem;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TaskController : ControllerBase
    {
        private readonly ITaskRepository _taskRepository;
        private readonly IBoardRepository _boardRepository;

        public TaskController(ITaskRepository taskRepository, IBoardRepository boardRepository)
        {
            _taskRepository = taskRepository;
            _boardRepository = boardRepository;
        }

        [HttpGet("column/{columnId:guid}")]
        [EndpointDescription("Get all tasks for the specified column.")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<TaskItemDto>))]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<List<TaskItemDto>>> GetTasksByColumnId(Guid columnId)
        {
            List<TaskItem> tasks = await _taskRepository.GetColumnTaskItems(columnId);
            return Ok(tasks.Select(t => t.ToDto()));
        }

        [HttpGet("{taskId:guid}")]
        [EndpointDescription("Get a task by its identifier.")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(TaskItemDto))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<TaskItemDto>> GetById(Guid taskId)
        {
            TaskItem? task = await _taskRepository.GetByIdAsync(taskId);
            if (task == null)
                return NotFound();

            Guid userId = GetUserId();
            if (task.Board.Members.All(m => m.Id != userId) && task.Board.OwnerId != userId)
                return Forbid();

            return Ok(task.ToDto());
        }

        [HttpPost]
        [EndpointDescription("Create a new task in the specified column.")]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(TaskItemDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<TaskItemDto>> Create(AddTaskRequest req)
        {
            Board? board = await _boardRepository.GetByIdAsync(req.BoardId);
            ActionResult? actionResult = CheckIfOwnerOrMember(board);
            if (actionResult != null)
                return actionResult;

            TaskItem task = new()
            {
                Id = Guid.NewGuid(),
                Title = req.Title,
                Description = req.Description,
                DueDate = req.DueDate,
                BoardId = req.BoardId,
                CreatedById = GetUserId(),
                ColumnId = req.ColumnId,
                CategoryId = null,
                CreatedAt = DateTime.UtcNow
            };

            TaskItem created = await _taskRepository.AddAsync(task);
            return CreatedAtAction(nameof(GetById), new { taskId = created.Id }, created.ToDto());
        }

        [HttpPut("{taskId:guid}")]
        [EndpointDescription("Update an existing task.")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(TaskItemDto))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<TaskItemDto>> Update(Guid taskId, UpdateTaskRequest req)
        {
            //ActionResult? actionResult = await CheckIfOwnerOrMember(taskId);
            //if (actionResult != null)
            //    return actionResult;

            TaskItem toUpdate = new()
            {
                Id = taskId,
                Title = req.Title,
                Description = req.Description,
                DueDate = req.DueDate,
            };

            TaskItem? updated = await _taskRepository.UpdateAsync(toUpdate);
            if (updated == null)
                return StatusCode(500);

            return Ok(updated.ToDto());
        }

        [HttpDelete("{taskId:guid}")]
        [EndpointDescription("Delete a task by its identifier.")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult> Delete(Guid taskId)
        {
            ActionResult? actionResult = await CheckIfOwnerOrMember(taskId);
            if (actionResult != null)
                return actionResult;

            bool success = await _taskRepository.DeleteAsync(taskId);
            if (!success)
                return NotFound();

            return NoContent();
        }

        [HttpPost("{taskId:guid}/move/{columnId:guid}")]
        [EndpointDescription("Move a task to a different column.")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult> Move(Guid taskId, Guid columnId)
        {
            ActionResult? actionResult = await CheckIfOwnerOrMember(taskId);
            if (actionResult != null)
                return actionResult;

            bool success = await _taskRepository.MoveToColumn(taskId, columnId);
            if (!success)
                return BadRequest();

            return NoContent();
        }

        [HttpPost("{taskId:guid}/assign/{userId:guid}")]
        [EndpointDescription("Assign a user to a task.")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(TaskAssignmentDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<TaskAssignmentDto>> Assign(Guid taskId, Guid userId)
        {
            TaskAssignment? assignment = await _taskRepository.AssignUserToTask(taskId, userId);
            if (assignment == null)
                return BadRequest();

            TaskAssignmentDto reponse = new()
            {
                Id = assignment.Id,
                TaskId = assignment.TaskItemId,
                UserId = assignment.UserId
            };

            return Ok(reponse);
        }

        [HttpDelete("{taskId:guid}/assign/{userId:guid}")]
        [EndpointDescription("Unassign a user from a task.")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult> Unassign(Guid taskId, Guid userId)
        {
            bool success = await _taskRepository.UnassignUserFromTask(taskId, userId);
            if (!success)
                return BadRequest();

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

        private async Task<ActionResult?> CheckIfOwnerOrMember(Guid taskId)
        {
            TaskItem? task = await _taskRepository.GetByIdAsync(taskId);
            if (task == null)
                return NotFound();

            Guid userId = GetUserId();
            if (task.Board.Members.All(m => m.Id != userId) && task.Board.OwnerId != userId)
                return Forbid();

            return null;
        }

        private ActionResult? CheckIfOwnerOrMember(Board? board)
        {
            if (board == null)
                return BadRequest("Board does not exist.");

            Guid userId = GetUserId();
            if (board.Members.All(m => m.Id != userId) && board.OwnerId != userId)
                return Forbid();

            return null;
        }
    }
}
