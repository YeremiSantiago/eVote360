using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.ViewModels.Voting
{
    public class PositionViewModel
    {
        public int ElectionPositionId { get; set; }
        public int PositionId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int TotalCandidates { get; set; }
    }
}
