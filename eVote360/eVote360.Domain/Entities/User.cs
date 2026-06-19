using eVote360.Domain.Common;
using eVote360.Domain.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Domain.Entities
{
    public class User : BaseEntity<int>
    {
        public string Email { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool ActiveState { get; set; } = false;

        // Navigation Property
        public Role Role { get; set; }
        public ICollection<LeaderPartyAssignment> LeaderPartyAssignments { get; set; } = new List<LeaderPartyAssignment>();
    }
}
