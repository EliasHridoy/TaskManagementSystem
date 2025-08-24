using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TaskManagement.API.Attributes;
using TaskManagement.Application.Commands.Teams;
using TaskManagement.Application.DTOs.Team;
using TaskManagement.Application.Queries.Teams;
using TaskManagement.Domain.Enums;

namespace TaskManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TeamsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TeamsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [AuthorizeRoles(UserRole.Admin, UserRole.Manager, UserRole.Employee)]
        public async Task<IActionResult> GetAllTeams([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10,
            [FromQuery] string searchTerm = null, [FromQuery] bool? isActive = null)
        {
            var query = new GetAllTeamsQuery(pageNumber, pageSize, searchTerm, isActive);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("{id}")]
        [AuthorizeRoles(UserRole.Admin, UserRole.Manager, UserRole.Employee)]
        public async Task<IActionResult> GetTeam(int id)
        {
            var query = new GetTeamByIdQuery(id);
            var result = await _mediator.Send(query);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpPost]
        [AuthorizeRoles(UserRole.Admin)]
        public async Task<IActionResult> CreateTeam([FromBody] CreateTeamDto createTeamDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new CreateTeamCommand(createTeamDto);
            var result = await _mediator.Send(command);

            if (!result.Success)
                return BadRequest(result);

            return CreatedAtAction(nameof(GetTeam), new { id = result.Data.Id }, result);
        }

        [HttpPut("{id}")]
        [AuthorizeRoles(UserRole.Admin)]
        public async Task<IActionResult> UpdateTeam(int id, [FromBody] UpdateTeamDto updateTeamDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new UpdateTeamCommand(id, updateTeamDto);
            var result = await _mediator.Send(command);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("{id}")]
        [AuthorizeRoles(UserRole.Admin)]
        public async Task<IActionResult> DeleteTeam(int id)
        {
            var command = new DeleteTeamCommand(id);
            var result = await _mediator.Send(command);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
