using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Dtos.Candidate
{
    public class CreateCandidateDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "El apellido es obligatorio")]
        public string LastName { get; set; }

        public IFormFile Photo { get; set; }

        [Required(ErrorMessage = "El partido es obligatorio")]
        public int PartyId { get; set; }
    }
}
