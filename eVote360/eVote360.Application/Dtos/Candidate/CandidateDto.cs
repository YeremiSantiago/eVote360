using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Dtos.Candidate
{
    public class CandidateDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhotoUrl { get; set; }
        public bool ActiveState { get; set; }
        public string FullName => $"{FirstName} {LastName}";
        public List<CandidatePartyInfo> Parties { get; set; } = new List<CandidatePartyInfo>();
        public int? PositionId { get; set; }
        public string PositionName { get; set; }
    }
}
