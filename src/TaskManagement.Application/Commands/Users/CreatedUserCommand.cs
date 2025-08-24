using MediatR;
using TaskManagement.Application.DTOs.Common;
using TaskManagement.Application.DTOs.User;

namespace TaskManagement.Application.Commands.Users
{
    public class CreateUserCommand : IRequest<BaseResponse<UserDto>>
    {
        public CreateUserDto UserData { get; set; }

        public CreateUserCommand(CreateUserDto userData)
        {
            UserData = userData;
        }
    }
}
