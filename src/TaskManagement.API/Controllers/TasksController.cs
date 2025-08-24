using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using TaskManagement.API.Attributes;
using TaskManagement.Application.Commands.Tasks;
using TaskManagement.Application.DTOs.Task;
using TaskManagement.Application.Queries.Tasks;
using TaskManagement.Domain.Enums;

namespace TaskManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TasksController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [AuthorizeRoles(UserRole.Admin, UserRole.Manager, UserRole.Employee)]
        public async Task<IActionResult> GetAllTasks(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string searchTerm = null,
            [FromQuery] Domain.Enums.TaskStatus? status = null,
            [FromQuery] int? assignedToUserId = null,
            [FromQuery] int? teamId = null,
            [FromQuery] DateTime? dueDateFrom = null,
            [FromQuery] DateTime? dueDateTo = null,
            [FromQuery] string sortBy = "CreatedAt",
            [FromQuery] string sortOrder = "desc")
        {
            var query = new GetAllTasksQuery(pageNumber, pageSize, searchTerm, status,
                assignedToUserId, teamId, dueDateFrom, dueDateTo, sortBy, sortOrder);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("{id}")]
        [AuthorizeRoles(UserRole.Admin, UserRole.Manager, UserRole.Employee)]
        public async Task<IActionResult> GetTask(int id)
        {
            var query = new GetTaskByIdQuery(id);
            var result = await _mediator.Send(query);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpPost]
        [AuthorizeRoles(UserRole.Admin, UserRole.Manager)]
        public async Task<IActionResult> CreateTask([FromBody] CreateTaskDto createTaskDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (!int.TryParse(userIdClaim, out var userId))
                return BadRequest("Invalid user token");

            var command = new CreateTaskCommand(createTaskDto, userId);
            var result = await _mediator.Send(command);

            if (!result.Success)
                return BadRequest(result);

            return CreatedAtAction(nameof(GetTask), new { id = result.Data.Id }, result);
        }

        [HttpPut("{id}")]
        [AuthorizeRoles(UserRole.Admin, UserRole.Manager, UserRole.Employee)]
        public async Task<IActionResult> UpdateTask(int id, [FromBody] UpdateTaskDto updateTaskDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (!int.TryParse(userIdClaim, out var userId))
                return BadRequest("Invalid user token");

            var command = new UpdateTaskCommand(id, updateTaskDto, userId);
            var result = await _mediator.Send(command);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("{id}")]
        [AuthorizeRoles(UserRole.Admin, UserRole.Manager)]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var command = new DeleteTaskCommand(id);
            var result = await _mediator.Send(command);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("my-tasks")]
        [AuthorizeRoles(UserRole.Admin, UserRole.Manager, UserRole.Employee)]
        public async Task<IActionResult> GetMyTasks(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] Domain.Enums.TaskStatus? status = null,
            [FromQuery] string sortBy = "CreatedAt",
            [FromQuery] string sortOrder = "desc")
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (!int.TryParse(userIdClaim, out var userId))
                return BadRequest("Invalid user token");

            var query = new GetAllTasksQuery(pageNumber, pageSize, null, status,
                userId, null, null, null, sortBy, sortOrder);
            var result = await _mediator.Send(query);
            return Ok(result);
        }
    }
}
