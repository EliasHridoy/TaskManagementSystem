using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TaskManagement.Application.DTOs.Common;
using TaskManagement.Application.DTOs.Team;
using TaskManagement.Application.Interfaces;

namespace TaskManagement.Application.Queries.Teams
{
    public class GetAllTeamsQueryHandler : IRequestHandler<GetAllTeamsQuery, PaginatedResult<TeamDto>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public GetAllTeamsQueryHandler(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<PaginatedResult<TeamDto>> Handle(GetAllTeamsQuery request, CancellationToken cancellationToken)
        {
            var query = _context.Teams
                .Include(t => t.TeamMembers)
                .ThenInclude(tm => tm.User)
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                query = query.Where(t => t.Name.Contains(request.SearchTerm) ||
                                        t.Description.Contains(request.SearchTerm));
            }

            if (request.IsActive.HasValue)
            {
                query = query.Where(t => t.IsActive == request.IsActive.Value);
            }

            // Get total count
            var totalCount = await query.CountAsync(cancellationToken);

            // Apply pagination
            var teams = await query
                .OrderBy(t => t.Name)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            var teamDtos = _mapper.Map<System.Collections.Generic.List<TeamDto>>(teams);

            return new PaginatedResult<TeamDto>(teamDtos, totalCount, request.PageNumber, request.PageSize);
        }
    }
}
