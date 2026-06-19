using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.ViewModels.Voting
{
    public class CandidatesViewModel
    {
        public int CitizenId { get; set; }
        public int ElectionId { get; set; }
        public int ElectionPositionId { get; set; }
        public int? SelectedCandidateId { get; set; }
        public bool VoteNone { get; set; }
        public List<CandidateSelectionViewModel> Candidates { get; set; } = new List<CandidateSelectionViewModel>();
    }
}
