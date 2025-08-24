using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TaskManagement.Application.DTOs.Common;
using TaskManagement.Application.Interfaces;

namespace TaskManagement.Application.Commands.Teams
{
    public class DeleteTeamCommandHandler : IRequestHandler<DeleteTeamCommand, BaseResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteTeamCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<BaseResponse> Handle(DeleteTeamCommand request, CancellationToken cancellationToken)
        {
            var team = await _unitOfWork.Teams.GetByIdAsync(request.Id);
            if (team == null)
            {
                return new BaseResponse(false, "Team not found");
            }

            // Check if team has active tasks
            var activeTasks = await _unitOfWork.Tasks.FindAsync(t => t.TeamId == request.Id);
            if (activeTasks.Any())
            {
                return new BaseResponse(false, "Cannot delete team with active tasks");
            }

            await _unitOfWork.Teams.DeleteAsync(team);
            await _unitOfWork.SaveChangesAsync();

            return new BaseResponse(true, "Team deleted successfully");
        }
    }
}
