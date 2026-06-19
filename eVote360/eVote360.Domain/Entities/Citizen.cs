using eVote360.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Domain.Entities
{
    public class Citizen : BaseEntity<int>
    {
        public string Email { get; set; } = string.Empty;
        public string IdCard { get; set; } = string.Empty;
        public bool ActiveState { get; set; } = false;

        // Navigation Property
        public ICollection<Vote> Votes { get; set; } = new List<Vote>();
    }
}

