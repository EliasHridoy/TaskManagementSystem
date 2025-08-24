using MediatR;
using TaskManagement.Application.DTOs.Common;
using TaskManagement.Application.DTOs.Team;

namespace TaskManagement.Application.Commands.Teams
{
    public class UpdateTeamCommand : IRequest<BaseResponse<TeamDto>>
    {
        public int Id { get; set; }
        public UpdateTeamDto TeamData { get; set; }

        public UpdateTeamCommand(int id, UpdateTeamDto teamData)
        {
            Id = id;
            TeamData = teamData;
        }
    }
}
