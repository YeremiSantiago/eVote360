using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.ViewModels.Leader
{
    public class LeaderDashboardViewModel
    {
        public int PartyId { get; set; }

        [Display(Name = "Nombre del Partido")]
        public string PartyName { get; set; }

        [Display(Name = "Siglas")]
        public string PartyAcronym { get; set; }

        public string PartyLogo { get; set; }

        [Display(Name = "Candidatos Activos")]
        public int ActiveCandidates { get; set; }

        [Display(Name = "Candidatos Inactivos")]
        public int InactiveCandidates { get; set; }

        [Display(Name = "Total de Alianzas Políticas")]
        public int TotalAlliances { get; set; }

        [Display(Name = "Solicitudes de Alianza Pendientes")]
        public int PendingAllianceRequests { get; set; }

        [Display(Name = "Candidatos con Puestos Asignados")]
        public int CandidatesWithPositions { get; set; }
    }
}
