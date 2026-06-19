using eVote360.Domain.Common.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Dtos.AllianceRequest
{
    public class CreateAllianceRequestDto
    {
        public int RequestingPartyId { get; set; }
        
        [Required(ErrorMessage = "El partido solicitado es obligatorio")]
        public int RequestedPartyId { get; set; }

        public string Comments { get; set; }
        
        // Propiedades adicionales para facilitar el mapeo
        public DateTime RequestDate { get; set; }
        public bool ActiveState { get; set; }
        public StateAlliance StateAlliance { get; set; }
    }
}
