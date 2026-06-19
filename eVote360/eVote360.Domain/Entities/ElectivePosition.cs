using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Domain.Entities
{
    public class ElectivePosition
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool ActiveState { get; set; } = false;

        // Navigation Property
        public ICollection<CandidateParty> CandidateParties { get; set; } = new List<CandidateParty>();
        public ICollection<ElectionPosition> ElectionPositions { get; set; } = new List<ElectionPosition>();
    }
}
