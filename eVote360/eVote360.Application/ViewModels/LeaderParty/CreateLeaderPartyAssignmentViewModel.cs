using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.ViewModels.LeaderParty
{
    public class CreateLeaderPartyAssignmentViewModel
    {
        [Required(ErrorMessage = "El dirigente político es obligatorio")]
        [Display(Name = "Dirigente Político")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "El partido político es obligatorio")]
        [Display(Name = "Partido Político")]
        public int PartyId { get; set; }

        public List<UserDropdownItem> AvailableUsers { get; set; } = new List<UserDropdownItem>();

        public List<PartyDropdownItem> AvailableParties { get; set; } = new List<PartyDropdownItem>();

        public class UserDropdownItem
        {
            public int Id { get; set; }
            public string FullName { get; set; }
        }

        public class PartyDropdownItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Acronym { get; set; }
        }
    }
}
