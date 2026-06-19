using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Dtos.PoliticalParty
{
    public class PoliticalPartyDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Acronym { get; set; }
        public string Description { get; set; } 
        public string LogoUrl { get; set; }
        public bool ActiveState { get; set; }
        public int CandidatesCount { get; set; }

    }
}
