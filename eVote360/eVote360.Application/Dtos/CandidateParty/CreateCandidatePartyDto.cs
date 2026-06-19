using System.ComponentModel.DataAnnotations;

namespace eVote360.Application.Dtos.CandidateParty
{
    public class CreateCandidatePartyDto
    {
        [Required]
        public int CandidateId { get; set; }
        
        [Required]
        public int PartyId { get; set; }
        
       
        public int? PositionId { get; set; }
    }
}
