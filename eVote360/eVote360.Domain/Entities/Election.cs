using eVote360.Domain.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Domain.Entities
{
    public class Election
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        public DateTime Date { get; set; }
        public StateElection StateElection { get; set; }
        public bool ActiveState { get; set; } = true; 

        // Navigation Property
        public ICollection<ElectionPosition> ElectionPositions { get; set; } = new List<ElectionPosition>();
        public ICollection<ElectionCandidate> ElectionCandidates { get; set; } = new List<ElectionCandidate>();
        public ICollection<Vote> Votes { get; set; } = new List<Vote>();
    }
}
