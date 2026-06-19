using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace eVote360.Application.ViewModels.Candidate
{
    public class CreateCandidateViewModel
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede tener más de 100 caracteres")]
        [Display(Name = "Nombre")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "El apellido es obligatorio")]
        [StringLength(100, ErrorMessage = "El apellido no puede tener más de 100 caracteres")]
        [Display(Name = "Apellido")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "La foto del candidato es obligatoria")]
        [Display(Name = "Foto del Candidato")]
        public IFormFile Photo { get; set; }

        
        [Display(Name = "Partido Político")]
        public int? PartyId { get; set; }

        public List<DropDownItem> AvailableParties { get; set; } = new List<DropDownItem>();
    }

    public class DropDownItem
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public string Name { get; set; }
    }
}
