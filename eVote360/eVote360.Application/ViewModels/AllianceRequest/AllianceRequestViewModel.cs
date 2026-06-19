using eVote360.Domain.Common.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.ViewModels.AllianceRequest
{
    public class AllianceRequestViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Partido Solicitante")]
        public int RequestingPartyId { get; set; }

        [Display(Name = "Partido Solicitante")]
        public string RequestingPartyName { get; set; }

        [Display(Name = "Siglas")]
        public string RequestingPartyAcronym { get; set; }

        [Display(Name = "Partido Solicitado")]
        public int RequestedPartyId { get; set; }

        [Display(Name = "Partido Solicitado")]
        public string RequestedPartyName { get; set; }

        [Display(Name = "Siglas")]
        public string RequestedPartyAcronym { get; set; }

        [Display(Name = "Fecha de Solicitud")]
        [DataType(DataType.Date)]
        public DateTime RequestDate { get; set; }

        [Display(Name = "Fecha de Respuesta")]
        [DataType(DataType.Date)]
        public DateTime? ResponseDate { get; set; }

        [Display(Name = "Estado")]
        public StateAlliance StateAlliance { get; set; }

        [Display(Name = "Comentarios")]
        public string Comments { get; set; }

       
        public bool IsRequester { get; set; }

        
        public bool IsRequested { get; set; }

    }
}
