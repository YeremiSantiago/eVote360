using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.ViewModels.CandidateParty
{
    public class CandidatePartyViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Candidato")]
        public string CandidateName { get; set; }

        [Display(Name = "Partido")]
        public string PartyName { get; set; }

        [Display(Name = "Puesto")]
        public string PositionName { get; set; }

        [Display(Name = "Activo")]
        public bool ActiveState { get; set; }

        public int CandidateId { get; set; }
        public int PartyId { get; set; }
        public int PositionId { get; set; }

        public bool CanRemove { get; set; }
    }
}
