using MediatR;
using TaskManagement.Application.DTOs.Common;
using TaskManagement.Application.DTOs.Task;

namespace TaskManagement.Application.Commands.Tasks
{
    public class UpdateTaskCommand : IRequest<BaseResponse<TaskDto>>
    {
        public int Id { get; set; }
        public UpdateTaskDto TaskData { get; set; }
        public int UpdatedByUserId { get; set; }

        public UpdateTaskCommand(int id, UpdateTaskDto taskData, int updatedByUserId)
        {
            Id = id;
            TaskData = taskData;
            UpdatedByUserId = updatedByUserId;
        }
    }
}
