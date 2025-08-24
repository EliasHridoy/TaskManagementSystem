using AutoMapper;
using MediatR;
using System.Threading;
using System.Threading.Tasks;
using TaskManagement.Application.DTOs.Common;
using TaskManagement.Application.DTOs.Team;
using TaskManagement.Application.Interfaces;

namespace TaskManagement.Application.Commands.Teams
{
    public class UpdateTeamCommandHandler : IRequestHandler<UpdateTeamCommand, BaseResponse<TeamDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateTeamCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BaseResponse<TeamDto>> Handle(UpdateTeamCommand request, CancellationToken cancellationToken)
        {
            var team = await _unitOfWork.Teams.GetByIdAsync(request.Id);
            if (team == null)
            {
                return new BaseResponse<TeamDto>(null, false, "Team not found");
            }

            _mapper.Map(request.TeamData, team);
            await _unitOfWork.Teams.UpdateAsync(team);
            await _unitOfWork.SaveChangesAsync();

            var teamDto = _mapper.Map<TeamDto>(team);
            return new BaseResponse<TeamDto>(teamDto, true, "Team updated successfully");
        }
    }
}
