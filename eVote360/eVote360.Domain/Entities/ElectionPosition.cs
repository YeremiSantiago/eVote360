using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Domain.Entities
{
    public class ElectionPosition
    {
        public int Id { get; set; }
        public int ElectionId { get; set; }
        public int PositionId { get; set; }

        // Navigation Property
        public Election Election { get; set; }
        public ElectivePosition ElectivePosition { get; set; }
        public ICollection<ElectionCandidate> ElectionCandidates { get; set; } 
        public ICollection<Vote> Votes { get; set; } 

    }
}
