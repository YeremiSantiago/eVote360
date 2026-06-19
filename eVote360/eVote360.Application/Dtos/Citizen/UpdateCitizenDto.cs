using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Dtos.Citizen
{
    public class UpdateCitizenDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "El apellido es obligatorio")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "El correo electrónico es obligatorio")]
        [EmailAddress(ErrorMessage = "El formato de correo electrónico es inválido")]
        public string Email { get; set; }

        [Required(ErrorMessage = "El número de documento es obligatorio")]
        public string IdCard { get; set; }

        public bool ActiveState { get; set; }

    }
}
