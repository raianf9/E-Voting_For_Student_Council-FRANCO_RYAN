using E_VotingSystem.Infrastructure.Entities;

namespace E_VotingSystem.Service.Interfaces
{
    public interface ICandidateService
    {
        Task<IEnumerable<Candidate>> GetAllAsync();
        Task<Candidate> CreateAsync(Candidate candidate);
        Task DeleteAsync(int id);
    }
}
