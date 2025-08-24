using System;
using System.Threading.Tasks;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Infrastructure.Data;

namespace TaskManagement.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IRepository<User> _users;
        private IRepository<Team> _teams;
        private IRepository<Domain.Entities.Task> _tasks;
        private IRepository<TeamMember> _teamMembers;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        public IRepository<User> Users => _users ??= new Repository<User>(_context);
        public IRepository<Team> Teams => _teams ??= new Repository<Team>(_context);
        public IRepository<Domain.Entities.Task> Tasks => _tasks ??= new Repository<Domain.Entities.Task>(_context);
        public IRepository<TeamMember> TeamMembers => _teamMembers ??= new Repository<TeamMember>(_context);

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
