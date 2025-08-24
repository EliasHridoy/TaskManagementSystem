using MediatR;
using TaskManagement.Application.DTOs.Common;
using TaskManagement.Application.DTOs.User;

namespace TaskManagement.Application.Queries.Users
{
    public class GetAllUsersQuery : IRequest<PaginatedResult<UserDto>>
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SearchTerm { get; set; }
        public bool? IsActive { get; set; }

        public GetAllUsersQuery(int pageNumber = 1, int pageSize = 10, string searchTerm = null, bool? isActive = null)
        {
            PageNumber = pageNumber;
            PageSize = pageSize;
            SearchTerm = searchTerm;
            IsActive = isActive;
        }
    }
}
