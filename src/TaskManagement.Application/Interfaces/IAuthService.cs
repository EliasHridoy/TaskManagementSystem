using System.Threading.Tasks;
using TaskManagement.Application.DTOs.Auth;
using TaskManagement.Application.DTOs.Common;

namespace TaskManagement.Application.Interfaces
{
    public interface IAuthService
    {
        Task<BaseResponse<AuthResponseDto>> LoginAsync(LoginDto loginDto);
        Task<BaseResponse<AuthResponseDto>> RefreshTokenAsync(string token);
        string GenerateJwtToken(Domain.Entities.User user);
    }
}
