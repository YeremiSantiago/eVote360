using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Dtos.LeaderPartyAssignment
{
    public class CreateLeaderPartyAssignmentDto
    {
        [Required(ErrorMessage = "El dirigente político es obligatorio")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "El partido político es obligatorio")]
        public int PartyId { get; set; }

    }
}
