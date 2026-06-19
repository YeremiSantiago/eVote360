using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.ViewModels.Voting
{
    public class IdentityValidationViewModel
    {
        public int CitizenId { get; set; }
        public int ElectionId { get; set; }
        public string IdCardNumber { get; set; }

        [Required(ErrorMessage = "Debe proporcionar una imagen de su cédula")]
        [Display(Name = "Imagen de Cédula")]
        public IFormFile IdCardImage { get; set; }
    }
}
