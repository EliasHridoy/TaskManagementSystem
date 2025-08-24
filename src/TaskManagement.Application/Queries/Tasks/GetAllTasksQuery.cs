using MediatR;
using System;
using TaskManagement.Application.DTOs.Common;
using TaskManagement.Application.DTOs.Task;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.Queries.Tasks
{
    public class GetAllTasksQuery : IRequest<PaginatedResult<TaskDto>>
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SearchTerm { get; set; }
        public TaskStatus? Status { get; set; }
        public int? AssignedToUserId { get; set; }
        public int? TeamId { get; set; }
        public DateTime? DueDateFrom { get; set; }
        public DateTime? DueDateTo { get; set; }
        public string SortBy { get; set; } = "CreatedAt";
        public string SortOrder { get; set; } = "desc";

        public GetAllTasksQuery(int pageNumber = 1, int pageSize = 10, string searchTerm = null,
            TaskStatus? status = null, int? assignedToUserId = null, int? teamId = null,
            DateTime? dueDateFrom = null, DateTime? dueDateTo = null,
            string sortBy = "CreatedAt", string sortOrder = "desc")
        {
            PageNumber = pageNumber;
            PageSize = pageSize;
            SearchTerm = searchTerm;
            Status = status;
            AssignedToUserId = assignedToUserId;
            TeamId = teamId;
            DueDateFrom = dueDateFrom;
            DueDateTo = dueDateTo;
            SortBy = sortBy;
            SortOrder = sortOrder;
        }
    }
}
