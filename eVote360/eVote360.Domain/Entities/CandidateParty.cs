using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Domain.Entities
{
    public class CandidateParty
    {
        public int Id { get; set; }
        public bool ActiveState { get; set; } = false;
        public int CandidateId { get; set; }
        public int PartyId { get; set; }
        public int? PositionId { get; set; }

        // Navigation Property
        public Candidate Candidate { get; set; } = null!;
        public PoliticalParty PoliticalParty { get; set; } = null!;
        public ElectivePosition? ElectivePosition { get; set; }
        public ICollection<ElectionCandidate> ElectionCandidates { get; set; } = new List<ElectionCandidate>();
    }
}
