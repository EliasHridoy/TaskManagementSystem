using MediatR;
using TaskManagement.Application.DTOs.Task;

namespace TaskManagement.Application.Queries.Tasks
{
    public class GetTaskByIdQuery : IRequest<TaskDto>
    {
        public int Id { get; set; }

        public GetTaskByIdQuery(int id)
        {
            Id = id;
        }
    }
}
