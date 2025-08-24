using FluentValidation;
using TaskManagement.Application.DTOs.Team;

namespace TaskManagement.Application.Validators.Teams
{
    public class CreateTeamValidator : AbstractValidator<CreateTeamDto>
    {
        public CreateTeamValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Team name is required")
                .MaximumLength(100).WithMessage("Team name cannot exceed 100 characters");

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Description cannot exceed 500 characters");
        }
    }
}
