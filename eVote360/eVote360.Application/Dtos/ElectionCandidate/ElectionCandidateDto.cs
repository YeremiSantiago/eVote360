using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Dtos.ElectionCandidate
{
    public class ElectionCandidateDto
    {
        public int Id { get; set; }
        public int ElectionId { get; set; }
        public int ElectionPositionId { get; set; }
        public int CandidatePartyId { get; set; }
        public int CandidateId { get; set; }
        public string CandidateName { get; set; }
        public string CandidatePhoto { get; set; }
        public int PartyId { get; set; }
        public string PartyName { get; set; }
        public string PartyAcronym { get; set; }
        public string PartyLogo { get; set; }
        public bool ActiveState { get; set; }
    }
}
