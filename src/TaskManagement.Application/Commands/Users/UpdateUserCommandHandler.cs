using AutoMapper;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TaskManagement.Application.DTOs.Common;
using TaskManagement.Application.DTOs.User;
using TaskManagement.Application.Interfaces;

namespace TaskManagement.Application.Commands.Users
{
    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, BaseResponse<UserDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateUserCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BaseResponse<UserDto>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(request.Id);
            if (user == null)
            {
                return new BaseResponse<UserDto>(null, false, "User not found");
            }

            // Check if email is being changed and if it already exists
            if (user.Email != request.UserData.Email)
            {
                var existingUsers = await _unitOfWork.Users.FindAsync(u => u.Email == request.UserData.Email);
                if (existingUsers.Any())
                {
                    return new BaseResponse<UserDto>(null, false, "Email already exists");
                }
            }

            _mapper.Map(request.UserData, user);
            await _unitOfWork.Users.UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();

            var userDto = _mapper.Map<UserDto>(user);
            return new BaseResponse<UserDto>(userDto, true, "User updated successfully");
        }
    }
}
