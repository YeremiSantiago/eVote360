using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Dtos.LeaderPartyAssignment
{
    public class LeaderPartyAssignmentDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserFullName { get; set; }
        public int PartyId { get; set; }
        public string PartyName { get; set; }
        public string PartyAcronym { get; set; }
        public DateTime AssignmentDate { get; set; }
        public bool ActiveState { get; set; }
    }
}
