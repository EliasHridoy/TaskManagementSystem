using MediatR;
using TaskManagement.Application.DTOs.User;

namespace TaskManagement.Application.Queries.Users
{
    public class GetUserByIdQuery : IRequest<UserDto>
    {
        public int Id { get; set; }

        public GetUserByIdQuery(int id)
        {
            Id = id;
        }
    }
}
