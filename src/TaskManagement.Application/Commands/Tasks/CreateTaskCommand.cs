using MediatR;
using TaskManagement.Application.DTOs.Common;
using TaskManagement.Application.DTOs.Task;

namespace TaskManagement.Application.Commands.Tasks
{
    public class CreateTaskCommand : IRequest<BaseResponse<TaskDto>>
    {
        public CreateTaskDto TaskData { get; set; }
        public int CreatedByUserId { get; set; }

        public CreateTaskCommand(CreateTaskDto taskData, int createdByUserId)
        {
            TaskData = taskData;
            CreatedByUserId = createdByUserId;
        }
    }
}
