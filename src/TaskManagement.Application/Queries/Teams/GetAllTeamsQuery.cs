using MediatR;
using TaskManagement.Application.DTOs.Common;
using TaskManagement.Application.DTOs.Team;

namespace TaskManagement.Application.Queries.Teams
{
    public class GetAllTeamsQuery : IRequest<PaginatedResult<TeamDto>>
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SearchTerm { get; set; }
        public bool? IsActive { get; set; }

        public GetAllTeamsQuery(int pageNumber = 1, int pageSize = 10, string searchTerm = null, bool? isActive = null)
        {
            PageNumber = pageNumber;
            PageSize = pageSize;
            SearchTerm = searchTerm;
            IsActive = isActive;
        }
    }
}
