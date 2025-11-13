using E_VotingSystem.Infrastructure.Entities;

namespace E_VotingSystem.Service.Interfaces
{
    public interface IVoteService
    {
        Task<bool> CastVoteAsync(int voterId, int candidateId);
        Task<bool> HasVotedForPositionAsync(int voterId, string position);
        Task<IEnumerable<(Candidate candidate, int votes)>> GetResultsAsync();
    }
}
