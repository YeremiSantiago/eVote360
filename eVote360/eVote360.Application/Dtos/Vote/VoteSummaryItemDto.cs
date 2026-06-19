using System;

namespace eVote360.Application.Dtos.Vote
{
    public class VoteSummaryItemDto
    {
        public int PositionId { get; set; }
        public string PositionName { get; set; }
        public string CandidateInfo { get; set; }
        public DateTime VoteDate { get; set; }
    }
}
