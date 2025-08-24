using FluentValidation;
using TaskManagement.Application.DTOs.Task;

namespace TaskManagement.Application.Validators.Tasks
{
    public class CreateTaskValidator : AbstractValidator<CreateTaskDto>
    {
        public CreateTaskValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Task title is required")
                .MaximumLength(200).WithMessage("Title cannot exceed 200 characters");

            RuleFor(x => x.Description)
                .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters");

            RuleFor(x => x.AssignedToUserId)
                .GreaterThan(0).WithMessage("Valid assigned user is required");

            RuleFor(x => x.TeamId)
                .GreaterThan(0).WithMessage("Valid team is required");

            RuleFor(x => x.DueDate)
                .GreaterThan(System.DateTime.Today)
                .When(x => x.DueDate.HasValue)
                .WithMessage("Due date must be in the future");

            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Invalid task status");
        }
    }
}
