using eVote360.Domain.Common.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.ViewModels.AllianceRequest
{
    public class RespondAllianceRequestViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Partido Solicitante")]
        public string RequestingPartyName { get; set; }

        [Display(Name = "Partido Solicitado")]
        public string RequestedPartyName { get; set; }

        [Display(Name = "Fecha de Solicitud")]
        [DataType(DataType.Date)]
        public DateTime RequestDate { get; set; }

        [Display(Name = "Comentarios originales")]
        public string OriginalComments { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una respuesta")]
        [Display(Name = "Respuesta")]
        public StateAlliance Response { get; set; }

        [StringLength(500, ErrorMessage = "Los comentarios no pueden tener más de 500 caracteres")]
        [Display(Name = "Comentarios de respuesta (opcional)")]
        public string? ResponseComments { get; set; }
    }
}
