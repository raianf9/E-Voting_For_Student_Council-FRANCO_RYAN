using E_VotingSystem.Infrastructure;
using E_VotingSystem.Infrastructure.Entities;
using E_VotingSystem.Service.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace E_VotingSystem.Service.Implementations
{
    public class VoteService : IVoteService
    {
        private readonly VotingDbContext _context;

        public VoteService(VotingDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CastVoteAsync(int voterId, int candidateId)
        {
            var candidate = await _context.Candidates.FindAsync(candidateId);
            if (candidate == null) return false;

            var existingVote = await _context.Votes
                .FirstOrDefaultAsync(v => v.VoterId == voterId && v.Position == candidate.Position);

            if (existingVote != null)
                return false;

            var vote = new Vote
            {
                VoterId = voterId,
                CandidateId = candidateId,
                Position = candidate.Position,
                CastAt = DateTime.Now
            };

            _context.Votes.Add(vote);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> HasVotedForPositionAsync(int voterId, string position)
        {
            return await _context.Votes.AnyAsync(v => v.VoterId == voterId && v.Position == position);
        }

        // Fixed: GetResultsAsync returning exactly Task<IEnumerable<(Candidate, int)>>
        public async Task<IEnumerable<(Candidate candidate, int votes)>> GetResultsAsync()
        {
            var results = await _context.Candidates
                .Select(c => new
                {
                    Candidate = c,
                    Votes = _context.Votes.Count(v => v.CandidateId == c.Id)
                })
                .ToListAsync();

            return results.Select(r => (r.Candidate, r.Votes));
        }
    }
}
