using MediatR;
using TaskManagement.Application.DTOs.Common;

namespace TaskManagement.Application.Commands.Teams
{
    public class DeleteTeamCommand : IRequest<BaseResponse>
    {
        public int Id { get; set; }

        public DeleteTeamCommand(int id)
        {
            Id = id;
        }
    }
}
