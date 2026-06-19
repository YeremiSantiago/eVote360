using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.ViewModels.Voting
{
    public class CandidateSelectionViewModel
    {
        public int ElectionCandidateId { get; set; }
        public int CandidateId { get; set; }
        public string CandidateName { get; set; } = string.Empty;
        public string? CandidatePhoto { get; set; }
        public int PartyId { get; set; }
        public string PartyName { get; set; } = string.Empty;
        public string PartyAcronym { get; set; } = string.Empty;
        public string? PartyLogo { get; set; }
    }
}
