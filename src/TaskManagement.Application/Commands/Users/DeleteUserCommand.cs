using MediatR;
using TaskManagement.Application.DTOs.Common;

namespace TaskManagement.Application.Commands.Users
{
    public class DeleteUserCommand : IRequest<BaseResponse>
    {
        public int Id { get; set; }

        public DeleteUserCommand(int id)
        {
            Id = id;
        }
    }
}
