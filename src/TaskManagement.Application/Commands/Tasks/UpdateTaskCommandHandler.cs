using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TaskManagement.Application.DTOs.Common;
using TaskManagement.Application.DTOs.Task;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Enums;
using TaskStatus = TaskManagement.Domain.Enums.TaskStatus;

namespace TaskManagement.Application.Commands.Tasks
{
    public class UpdateTaskCommandHandler : IRequestHandler<UpdateTaskCommand, BaseResponse<TaskDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private IApplicationDbContext _context;

        public UpdateTaskCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, IApplicationDbContext context)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _context = context;
        }

        public async Task<BaseResponse<TaskDto>> Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
        {
            var task = await _context.Tasks
                .Include(t => t.AssignedToUser)
                .Include(t => t.CreatedByUser)
                .Include(t => t.Team)
                .FirstOrDefaultAsync(t => t.Id == request.Id);

            if (task == null)
            {
                return new BaseResponse<TaskDto>(null, false, "Task not found");
            }

            // Validate assigned user if changed
            if (request.TaskData.AssignedToUserId != task.AssignedToUserId)
            {
                var assignedUser = await _unitOfWork.Users.GetByIdAsync(request.TaskData.AssignedToUserId);
                if (assignedUser == null)
                {
                    return new BaseResponse<TaskDto>(null, false, "Assigned user not found");
                }
            }

            // Validate team if changed
            if (request.TaskData.TeamId != task.TeamId)
            {
                var team = await _unitOfWork.Teams.GetByIdAsync(request.TaskData.TeamId);
                if (team == null)
                {
                    return new BaseResponse<TaskDto>(null, false, "Team not found");
                }
            }

            // Update completed date when status changes to Done
            if (request.TaskData.Status == TaskStatus.Done && task.Status != TaskStatus.Done)
            {
                task.CompletedAt = DateTime.UtcNow;
            }
            else if (request.TaskData.Status != TaskStatus.Done && task.Status == TaskStatus.Done)
            {
                task.CompletedAt = null;
            }

            _mapper.Map(request.TaskData, task);
            await _unitOfWork.Tasks.UpdateAsync(task);
            await _unitOfWork.SaveChangesAsync();

            // Reload task with includes
            var updatedTask = await _context.Tasks
                .Include(t => t.AssignedToUser)
                .Include(t => t.CreatedByUser)
                .Include(t => t.Team)
                .FirstOrDefaultAsync(t => t.Id == task.Id);

            var taskDto = _mapper.Map<TaskDto>(updatedTask);
            return new BaseResponse<TaskDto>(taskDto, true, "Task updated successfully");
        }
    }
}
