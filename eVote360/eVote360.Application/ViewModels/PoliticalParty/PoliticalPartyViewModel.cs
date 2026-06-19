using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.ViewModels.PoliticalParty
{
    public class PoliticalPartyViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Nombre")]
        public string Name { get; set; }

        [Display(Name = "Siglas")]
        public string Acronym { get; set; }

        [Display(Name = "Descripción")]
        public string Description { get; set; } 

        [Display(Name = "Logo")]
        public string LogoUrl { get; set; }

        [Display(Name = "Estado")]
        public bool ActiveState { get; set; }

        [Display(Name = "Total de Candidatos")]
        public int CandidatesCount { get; set; }

    }
}
