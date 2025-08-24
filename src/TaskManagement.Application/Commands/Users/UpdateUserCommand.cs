using MediatR;
using TaskManagement.Application.DTOs.Common;
using TaskManagement.Application.DTOs.User;

namespace TaskManagement.Application.Commands.Users
{
    public class UpdateUserCommand : IRequest<BaseResponse<UserDto>>
    {
        public int Id { get; set; }
        public UpdateUserDto UserData { get; set; }

        public UpdateUserCommand(int id, UpdateUserDto userData)
        {
            Id = id;
            UserData = userData;
        }
    }
}
