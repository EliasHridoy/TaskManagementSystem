using MediatR;
using TaskManagement.Application.DTOs.Common;

namespace TaskManagement.Application.Commands.Tasks
{
    public class DeleteTaskCommand : IRequest<BaseResponse>
    {
        public int Id { get; set; }

        public DeleteTaskCommand(int id)
        {
            Id = id;
        }
    }
}
