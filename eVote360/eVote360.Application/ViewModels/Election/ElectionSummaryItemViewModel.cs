using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.ViewModels.Election
{
    public class ElectionSummaryItemViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Nombre")]
        public string Name { get; set; }

        [Display(Name = "Fecha")]
        public DateTime Date { get; set; }

        [Display(Name = "Partidos participantes")]
        public int TotalParties { get; set; }

        [Display(Name = "Candidatos participantes")]
        public int TotalCandidates { get; set; }

        [Display(Name = "Votos totales")]
        public int TotalVotes { get; set; }

        [Display(Name = "Estado")]
        public string State { get; set; }

        public bool IsActive { get; set; }
    }
}
