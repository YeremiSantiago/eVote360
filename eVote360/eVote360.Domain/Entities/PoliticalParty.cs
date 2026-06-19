using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Domain.Entities
{
    public class PoliticalParty
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Acronym { get; set; } = string.Empty;
        public string LogoUrl { get; set; } = string.Empty;
        public bool ActiveState { get; set; } = false;

        // Navigation Property
        public ICollection<CandidateParty> CandidateParties { get; set; } = new List<CandidateParty>();
        public ICollection<LeaderPartyAssignment> LeaderPartyAssignments { get; set; } = new List<LeaderPartyAssignment>();
        public ICollection<AllianceRequest> SentAllianceRequests { get; set; } = new List<AllianceRequest>();
        public ICollection<AllianceRequest> ReceivedAllianceRequests { get; set; } = new List<AllianceRequest>();
    }
}

