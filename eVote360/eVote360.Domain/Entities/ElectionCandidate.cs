using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Domain.Entities
{
    public class ElectionCandidate
    {
        public int Id { get; set; }
        public bool ActiveState { get; set; } = false;
        public int ElectionId { get; set; }
        public int CandidatePartyId { get; set; }
        public int ElectionPositionId { get; set; }

        // Navigation Property
        public Election Election { get; set; } = null!;
        public CandidateParty CandidateParty { get; set; } = null!;
        public ElectionPosition ElectionPosition { get; set; } = null!;
        public ICollection<Vote> Votes { get; set; } = new List<Vote>();
    }
}
