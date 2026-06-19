using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Dtos.Vote
{
    public class CreateVoteDto
    {
        [Required]
        public int CitizenId { get; set; }

        [Required]
        public int ElectionId { get; set; }

        [Required]
        public int ElectionPositionId { get; set; }

        public int? ElectionCandidateId { get; set; }

        public bool VoteNone { get; set; }

    }
}
