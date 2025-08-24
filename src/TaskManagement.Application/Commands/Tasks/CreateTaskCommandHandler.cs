using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TaskManagement.Application.DTOs.Common;
using TaskManagement.Application.DTOs.Task;
using TaskManagement.Application.Exceptions;
using TaskManagement.Application.Interfaces;

namespace TaskManagement.Application.Commands.Tasks
{
    public class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, BaseResponse<TaskDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public CreateTaskCommandHandler(IUnitOfWork unitOfWork, IApplicationDbContext context, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _context = context;
            _mapper = mapper;
        }

        public async Task<BaseResponse<TaskDto>> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
        {
            // Validate assigned user exists
            var assignedUser = await _unitOfWork.Users.GetByIdAsync(request.TaskData.AssignedToUserId);
            if (assignedUser == null)
            {
                throw new NotFoundException("User", request.TaskData.AssignedToUserId);
            }

            // Validate team exists
            var team = await _unitOfWork.Teams.GetByIdAsync(request.TaskData.TeamId);
            if (team == null)
            {
                throw new NotFoundException("Team", request.TaskData.TeamId);
            }

            var task = _mapper.Map<Domain.Entities.Task>(request.TaskData);
            task.CreatedByUserId = request.CreatedByUserId;

            await _unitOfWork.Tasks.AddAsync(task);
            await _unitOfWork.SaveChangesAsync();

            // Get the task with includes for proper mapping using DbContext
            var createdTask = await _context.Tasks
                .Include(t => t.AssignedToUser)
                .Include(t => t.CreatedByUser)
                .Include(t => t.Team)
                .FirstOrDefaultAsync(t => t.Id == task.Id, cancellationToken);

            var taskDto = _mapper.Map<TaskDto>(createdTask);
            return new BaseResponse<TaskDto>(taskDto, true, "Task created successfully");
        }
    }
}
