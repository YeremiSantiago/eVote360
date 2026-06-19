using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Dtos.Vote
{
    public class VoteDto
    {
        public int Id { get; set; }
        public int CitizenId { get; set; }
        public int ElectionId { get; set; }
        public int ElectionPositionId { get; set; }
        public int? ElectionCandidateId { get; set; }
        public bool VoteNone { get; set; }
        public DateTime VoteDate { get; set; }

    }
}
