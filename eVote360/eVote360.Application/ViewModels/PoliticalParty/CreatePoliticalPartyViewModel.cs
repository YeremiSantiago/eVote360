using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.ViewModels.PoliticalParty
{
    public class CreatePoliticalPartyViewModel
    {
        [Required(ErrorMessage = "El nombre del partido es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede tener más de 100 caracteres")]
        [Display(Name = "Nombre")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Las siglas del partido son obligatorias")]
        [StringLength(10, ErrorMessage = "Las siglas no pueden tener más de 10 caracteres")]
        [Display(Name = "Siglas")]
        public string Acronym { get; set; }

        [StringLength(500, ErrorMessage = "La descripción no puede tener más de 500 caracteres")]
        [Display(Name = "Descripción")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "El logo del partido es obligatorio")]
        [Display(Name = "Logo")]
        public IFormFile Logo { get; set; }
    }
}
