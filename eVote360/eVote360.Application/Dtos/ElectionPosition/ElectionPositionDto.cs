using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Dtos.ElectionPosition
{
    public class ElectionPositionDto
    {
        public int Id { get; set; }
        public int ElectionId { get; set; }
        public int PositionId { get; set; }
        public string PositionName { get; set; }
        public string PositionDescription { get; set; }
        public int TotalCandidates { get; set; }

    }
}
