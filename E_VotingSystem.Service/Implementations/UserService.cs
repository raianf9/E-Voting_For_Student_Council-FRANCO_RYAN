using Microsoft.EntityFrameworkCore;
using E_VotingSystem.Infrastructure;
using E_VotingSystem.Infrastructure.Entities;
using E_VotingSystem.Service.Interfaces;

namespace E_VotingSystem.Service.Implementations
{
    public class UserService : IUserService
    {
        private readonly VotingDbContext _db;
        public UserService(VotingDbContext db) { _db = db; }

        public async Task<User?> AuthenticateAsync(string username, string password)
        {
            return await _db.Users.FirstOrDefaultAsync(u => u.Username == username && u.Password == password);
        }

        public async Task<User> CreateAsync(User user)
        {
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return user;
        }

        public async Task<User?> GetByIdAsync(int id)
            => await _db.Users.FindAsync(id);
    }
}
