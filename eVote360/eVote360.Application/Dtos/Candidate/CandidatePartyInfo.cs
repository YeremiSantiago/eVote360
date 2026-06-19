using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Dtos.Candidate
{
    public class CandidatePartyInfo
    {
        public int PartyId { get; set; }
        public string PartyName { get; set; }
        public string PartyAcronym { get; set; }
        public int? AssignedPositionId { get; set; }
        public string AssignedPositionName { get; set; }

    }
}
