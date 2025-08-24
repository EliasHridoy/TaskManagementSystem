using Microsoft.AspNetCore.Authorization;
using System.Linq;
using TaskManagement.Domain.Enums;

namespace TaskManagement.API.Attributes
{
    public class AuthorizeRolesAttribute : AuthorizeAttribute
    {
        public AuthorizeRolesAttribute(params UserRole[] roles)
        {
            Roles = string.Join(",", roles.Select(r => r.ToString()));
        }
    }
}
