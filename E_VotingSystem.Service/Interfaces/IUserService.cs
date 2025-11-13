using E_VotingSystem.Infrastructure.Entities;

namespace E_VotingSystem.Service.Interfaces
{
    public interface IUserService
    {
        Task<User?> AuthenticateAsync(string username, string password);
        Task<User> CreateAsync(User user);
        Task<User?> GetByIdAsync(int id);
    }
}
