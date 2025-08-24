using MediatR;
using TaskManagement.Application.DTOs.Auth;
using TaskManagement.Application.DTOs.Common;

namespace TaskManagement.Application.Commands.Auth
{
    public class LoginCommand : IRequest<BaseResponse<AuthResponseDto>>
    {
        public LoginDto LoginData { get; set; }

        public LoginCommand(LoginDto loginData)
        {
            LoginData = loginData;
        }
    }
}
