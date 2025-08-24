using MediatR;
using TaskManagement.Application.DTOs.Common;
using TaskManagement.Application.DTOs.Team;

namespace TaskManagement.Application.Commands.Teams
{
    public class CreateTeamCommand : IRequest<BaseResponse<TeamDto>>
    {
        public CreateTeamDto TeamData { get; set; }

        public CreateTeamCommand(CreateTeamDto teamData)
        {
            TeamData = teamData;
        }
    }
}
