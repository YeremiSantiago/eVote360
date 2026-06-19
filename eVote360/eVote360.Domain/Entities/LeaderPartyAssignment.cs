using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Domain.Entities
{
    public class LeaderPartyAssignment
    {
        public  int Id { get; set; }
        public DateTime AssignmentDate { get; set; }
        public  bool ActiveState { get; set; } = false;
        public  int UserId { get; set; }
        public  int PartyId { get; set; }

        // Navigation Property
        public User User { get; set; } = null!;
        public PoliticalParty PoliticalParty { get; set; } = null!;


    }
}
