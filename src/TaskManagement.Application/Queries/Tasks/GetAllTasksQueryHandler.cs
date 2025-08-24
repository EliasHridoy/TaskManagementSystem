using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using TaskManagement.Application.DTOs.Common;
using TaskManagement.Application.DTOs.Task;
using TaskManagement.Application.Interfaces;

namespace TaskManagement.Application.Queries.Tasks
{
    public class GetAllTasksQueryHandler : IRequestHandler<GetAllTasksQuery, PaginatedResult<TaskDto>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public GetAllTasksQueryHandler(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<PaginatedResult<TaskDto>> Handle(GetAllTasksQuery request, CancellationToken cancellationToken)
        {
            var query = _context.Tasks
                .Include(t => t.AssignedToUser)
                .Include(t => t.CreatedByUser)
                .Include(t => t.Team)
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                query = query.Where(t => t.Title.Contains(request.SearchTerm) ||
                                        t.Description.Contains(request.SearchTerm));
            }

            if (request.Status.HasValue)
            {
                query = query.Where(t => t.Status == request.Status.Value);
            }

            if (request.AssignedToUserId.HasValue)
            {
                query = query.Where(t => t.AssignedToUserId == request.AssignedToUserId.Value);
            }

            if (request.TeamId.HasValue)
            {
                query = query.Where(t => t.TeamId == request.TeamId.Value);
            }

            if (request.DueDateFrom.HasValue)
            {
                query = query.Where(t => t.DueDate >= request.DueDateFrom.Value);
            }

            if (request.DueDateTo.HasValue)
            {
                query = query.Where(t => t.DueDate <= request.DueDateTo.Value);
            }

            // Apply sorting
            query = ApplySorting(query, request.SortBy, request.SortOrder);

            // Get total count
            var totalCount = await query.CountAsync(cancellationToken);

            // Apply pagination
            var tasks = await query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            var taskDtos = _mapper.Map<System.Collections.Generic.List<TaskDto>>(tasks);

            return new PaginatedResult<TaskDto>(taskDtos, totalCount, request.PageNumber, request.PageSize);
        }

        private IQueryable<Domain.Entities.Task> ApplySorting(IQueryable<Domain.Entities.Task> query, string sortBy, string sortOrder)
        {
            Expression<Func<Domain.Entities.Task, object>> keySelector = sortBy?.ToLower() switch
            {
                "title" => t => t.Title,
                "status" => t => t.Status,
                "duedate" => t => t.DueDate,
                "assignedto" => t => t.AssignedToUser.FullName,
                "team" => t => t.Team.Name,
                _ => t => t.CreatedAt
            };

            return sortOrder?.ToLower() == "asc"
                ? query.OrderBy(keySelector)
                : query.OrderByDescending(keySelector);
        }
    }
}
