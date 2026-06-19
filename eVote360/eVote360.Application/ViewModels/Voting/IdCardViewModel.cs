using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.ViewModels.Voting
{
    public class IdCardViewModel
    {
        [Required(ErrorMessage = "El número de documento de identidad es obligatorio")]
        [Display(Name = "Número de Documento de Identidad")]
        [StringLength(20, MinimumLength = 5, ErrorMessage = "El número de documento debe tener entre {2} y {1} caracteres")]
        public string IdCardNumber { get; set; }
    }
}
