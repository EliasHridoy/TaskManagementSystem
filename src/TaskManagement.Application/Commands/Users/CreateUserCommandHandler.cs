using AutoMapper;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TaskManagement.Application.DTOs.Common;
using TaskManagement.Application.DTOs.User;
using TaskManagement.Application.Exceptions;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Commands.Users
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, BaseResponse<UserDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateUserCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BaseResponse<UserDto>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            // Check if email already exists
            var existingUsers = await _unitOfWork.Users.FindAsync(u => u.Email == request.UserData.Email);
            if (existingUsers.Any())
            {
                throw new BadRequestException("Email already exists");
            }

            // Map and create user
            var user = _mapper.Map<User>(request.UserData);
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.UserData.Password);

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();

            var userDto = _mapper.Map<UserDto>(user);
            return new BaseResponse<UserDto>(userDto, true, "User created successfully");
        }
    }
}
