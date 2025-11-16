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
    [Route("api/boards/{boardId:guid}/columns/{columnId:guid}/tasks")]
    [Authorize]
    public class TaskController : ControllerBase
    {
        private readonly ITaskRepository _taskRepository;

        public TaskController(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        [HttpGet]
        [EndpointDescription("Get all tasks for the specified column.")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<TaskItemDto>))]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<List<TaskItemDto>>> GetTasksByColumnId(Guid boardId, Guid columnId, Guid taskId)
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

            return Ok(task.ToDto());
        }

        [HttpPost]
        [EndpointDescription("Create a new task in the specified column.")]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(TaskItemDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<TaskItemDto>> Create(Guid boardId, Guid columnId, AddTaskRequest req)
        {
            Guid userId = GetUserId();

            TaskItem task = new()
            {
                Id = Guid.NewGuid(),
                Title = req.Title,
                Description = req.Description,
                DueDate = req.DueDate,
                BoardId = boardId,
                CreatedById = userId,
                ColumnId = columnId,
                CategoryId = null,
                CreatedAt = DateTime.UtcNow
            };

            TaskItem created = await _taskRepository.AddAsync(task);
            return CreatedAtAction(nameof(GetById), new { boardId = boardId, columnId = columnId, taskId = created.Id }, created.ToDto());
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
            TaskItem toUpdate = new()
            {
                Id = taskId,
                Title = req.Title,
                Description = req.Description,
                DueDate = req.DueDate,
            };

            TaskItem? updated = await _taskRepository.UpdateAsync(toUpdate);
            if (updated == null)
                return NotFound();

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
            bool success = await _taskRepository.DeleteAsync(taskId);
            if (!success)
                return NotFound();

            return NoContent();
        }

        [HttpPost("{taskId:guid}/move")]
        [EndpointDescription("Move a task to a different column.")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult> Move(Guid taskId, MoveTaskRequest req)
        {
            bool success = await _taskRepository.MoveToColumn(taskId, req.NewColumnId);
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
    }
}
