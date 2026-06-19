using eVote360.Domain.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Domain.Entities
{
    public class AllianceRequest 
    {
        public  int Id { get; set; }
        public  DateTime RequestDate { get; set; }
        public DateTime? ResponseDate { get; set; }
        public string Comments { get; set; } = string.Empty;
        public  bool ActiveState { get; set; } = false;
        public StateAlliance StateAlliance { get; set; }
        public int RequestingPartyId { get; set; }
        public int RequestedPartyId { get; set; }

        // Navigation Property 
        public PoliticalParty RequestingParty { get; set; }
        public PoliticalParty RequestedParty { get; set; }



    }
}
