using System;
using System.Threading.Tasks;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<User> Users { get; }
        IRepository<Team> Teams { get; }
        IRepository<Domain.Entities.Task> Tasks { get; }
        IRepository<TeamMember> TeamMembers { get; }

        Task<int> SaveChangesAsync();
    }
}
