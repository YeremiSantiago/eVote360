using eVote360.Domain.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Dtos.AllianceRequest
{
    public class AllianceRequestDto
    {
        public int Id { get; set; }
        public int RequestingPartyId { get; set; }
        public string RequestingPartyName { get; set; }
        public string RequestingPartyAcronym { get; set; }
        public int RequestedPartyId { get; set; }
        public string RequestedPartyName { get; set; }
        public string RequestedPartyAcronym { get; set; }
        public DateTime RequestDate { get; set; }
        public DateTime? ResponseDate { get; set; }
        public StateAlliance StateAlliance { get; set; }
        public string StateAllianceText => StateAlliance.ToString();
        public string Comments { get; set; }
        public bool ActiveState { get; set; }
        
        // Propiedades adicionales para la UI
        public bool IsRequester { get; set; }
        public bool IsRequested { get; set; }
    }
}
