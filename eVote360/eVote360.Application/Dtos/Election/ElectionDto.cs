using eVote360.Domain.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Dtos.Election
{
    public class ElectionDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }
        public StateElection StateElection { get; set; }
        public string StateElectionText => StateElection.ToString();
        public bool ActiveState { get; set; }
        public int TotalPositions { get; set; }
        public int TotalParties { get; set; }  
        public int TotalVotes { get; set; }
        public int TotalVoters { get; set; }
    }
}
