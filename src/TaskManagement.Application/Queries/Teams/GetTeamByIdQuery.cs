using MediatR;
using TaskManagement.Application.DTOs.Team;

namespace TaskManagement.Application.Queries.Teams
{
    public class GetTeamByIdQuery : IRequest<TeamDto>
    {
        public int Id { get; set; }

        public GetTeamByIdQuery(int id)
        {
            Id = id;
        }
    }
}
