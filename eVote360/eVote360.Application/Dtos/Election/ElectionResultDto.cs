using System.Collections.Generic;

namespace eVote360.Application.Dtos.Election
{
    public class ElectionResultDto
    {
        public int PositionId { get; set; }
        public string PositionName { get; set; }
        public List<CandidateResultDto> Results { get; set; } = new List<CandidateResultDto>();

        public class CandidateResultDto
        {
            public int CandidateId { get; set; }
            public string CandidateName { get; set; }
            public List<string> PartyNames { get; set; } = new List<string>();
            public List<string> PartyAcronyms { get; set; } = new List<string>();
            public int VoteCount { get; set; }
            public double Percentage { get; set; }
        }
    }
}
