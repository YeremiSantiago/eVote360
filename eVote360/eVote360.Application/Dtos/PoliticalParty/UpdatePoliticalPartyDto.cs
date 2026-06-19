using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Dtos.PoliticalParty
{
    public class UpdatePoliticalPartyDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Las siglas son obligatorias")]
        public string Acronym { get; set; }
        
        public string? Description { get; set; } 

        public bool ChangeLogo { get; set; }
        public IFormFile? NewLogo { get; set; } 
        public string? CurrentLogoUrl { get; set; } 
        public bool ActiveState { get; set; }

    }
}
