using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Dtos.Vote
{
    public class VoteSummaryDto
    {
        public int CitizenId { get; set; }
        public string CitizenName { get; set; }
        public int ElectionId { get; set; }
        public string ElectionName { get; set; }
        public List<VoteSummaryItemDto> VoteItems { get; set; } = new List<VoteSummaryItemDto>();

    }
}
