using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Dtos.LeaderPartyAssignment
{
    public class LeaderPartyAssignmentDetailDto
    {
        public int Id { get; set; }
        public UserAssignmentInfo User { get; set; }
        public PartyAssignmentInfo Party { get; set; }
        public DateTime AssignmentDate { get; set; }
        public bool ActiveState { get; set; }
    }
}
