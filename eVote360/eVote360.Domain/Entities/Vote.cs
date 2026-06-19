using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Domain.Entities
{
    public class Vote
    {
        public int Id { get; set; }
        public bool VoteNone { get; set; } = false;
        public DateTime VoteDate { get; set; }
        public int CitizenId { get; set; }
        public int ElectionId { get; set; }
        public int? ElectionCandidateId { get; set; }  
        public int ElectionPositionId { get; set; }

        // Navigation Properties
        public Citizen Citizen { get; set; } = null!;
        public Election Election { get; set; } = null!;
        public ElectionCandidate? ElectionCandidate { get; set; }
        public ElectionPosition ElectionPosition { get; set; } = null!;
    }
}
