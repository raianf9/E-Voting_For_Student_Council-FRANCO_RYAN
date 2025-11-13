using System;

namespace E_VotingSystem.Infrastructure.Entities
{
    public class Vote
    {
        public int Id { get; set; }
        public int VoterId { get; set; }        // ID of the user voting
        public int CandidateId { get; set; }    // ID of the candidate voted for
        public string Position { get; set; }    // e.g., President, Vice President
        public DateTime CastAt { get; set; } = DateTime.Now; // when vote was cast
    }
}
