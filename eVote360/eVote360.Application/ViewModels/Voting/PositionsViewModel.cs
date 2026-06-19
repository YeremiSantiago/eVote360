using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.ViewModels.Voting
{
    public class PositionsViewModel
    {
        public int CitizenId { get; set; }
        public int ElectionId { get; set; }
        public List<PositionViewModel> Positions { get; set; } = new List<PositionViewModel>();
    }
}
