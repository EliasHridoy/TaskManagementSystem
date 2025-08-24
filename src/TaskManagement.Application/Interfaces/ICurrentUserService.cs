using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.Interfaces
{
    public interface ICurrentUserService
    {
        int? UserId { get; }
        string Email { get; }
        UserRole? Role { get; }
        bool IsAuthenticated { get; }
    }
}
