using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Dtos.CandidateParty
{
    public class CandidatePartyDto
    {
        public int Id { get; set; }
        public int CandidateId { get; set; }
        public string CandidateName { get; set; }
        public int PartyId { get; set; }
        public string PartyName { get; set; }
        public string PartyAcronym { get; set; }
        public int? PositionId { get; set; }
        public string PositionName { get; set; }
        public bool ActiveState { get; set; }
    }
}
