using Microsoft.EntityFrameworkCore;
using E_VotingSystem.Infrastructure;
using E_VotingSystem.Infrastructure.Entities;
using E_VotingSystem.Service.Interfaces;

namespace E_VotingSystem.Service.Implementations
{
    public class CandidateService : ICandidateService
    {
        private readonly VotingDbContext _context;

        public CandidateService(VotingDbContext context)
        {
            _context = context;
        }

        // Get all candidates
        public async Task<IEnumerable<Candidate>> GetAllAsync()
        {
            return await _context.Candidates.ToListAsync();
        }

        // Create a candidate
        public async Task<Candidate> CreateAsync(Candidate candidate)
        {
            _context.Candidates.Add(candidate);
            await _context.SaveChangesAsync();
            return candidate;
        }

        // Delete a candidate
        public async Task DeleteAsync(int id)
        {
            var candidate = await _context.Candidates.FindAsync(id);
            if (candidate != null)
            {
                _context.Candidates.Remove(candidate);
                await _context.SaveChangesAsync();
            }
        }
    }
}
