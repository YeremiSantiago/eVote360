using eVote360.Application.ViewModels.Candidate;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace eVote360.Application.ViewModels.CandidateParty
{
    public class CreateCandidatePartyViewModel
    {
        [Display(Name = "Partido Político")]
        [Required(ErrorMessage = "El partido político es obligatorio")]
        public int PartyId { get; set; }

        [Display(Name = "Nombre del Partido")]
        public string PartyName { get; set; }

        [Display(Name = "Candidato")]
        [Required(ErrorMessage = "El candidato es obligatorio")]
        public int CandidateId { get; set; }

        [Display(Name = "Puesto Electivo")]
        [Required(ErrorMessage = "El puesto electivo es obligatorio")]
        public int? PositionId { get; set; }

        public List<DropDownItem> AvailableParties { get; set; } = new List<DropDownItem>();
        public List<DropDownItem> AvailableCandidates { get; set; } = new List<DropDownItem>();
        public List<DropDownItem> AvailablePositions { get; set; } = new List<DropDownItem>();
    }
}
