using System;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.DTOs.Task
{
    public class UpdateTaskDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public TaskStatus Status { get; set; }
        public int AssignedToUserId { get; set; }
        public int TeamId { get; set; }
        public DateTime? DueDate { get; set; }
    }
}
