using eVote360.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Domain.Entities
{
    public class Candidate : BaseEntity<int>
    {
        public string? PhotoUrl { get; set; }
        public bool ActiveState { get; set; } = false;
        public bool IsNoneOption { get; set; } = false;

        // Navigation Property
        public ICollection<CandidateParty> CandidateParties { get; set; } = new List<CandidateParty>();
    }
}
