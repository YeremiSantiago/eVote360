using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.ViewModels.LeaderParty
{
    public class LeaderPartyAssignmentViewModel
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        [Display(Name = "Dirigente")]
        public string UserFullName { get; set; }

        public int PartyId { get; set; }

        [Display(Name = "Partido Político")]
        public string PartyName { get; set; }

        [Display(Name = "Siglas")]
        public string PartyAcronym { get; set; }

        [Display(Name = "Fecha de Asignación")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime AssignmentDate { get; set; }
    }
}
