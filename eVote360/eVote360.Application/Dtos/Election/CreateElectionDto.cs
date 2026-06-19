using System;
using System.ComponentModel.DataAnnotations;

namespace eVote360.Application.Dtos.Election
{
    public class CreateElectionDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Name { get; set; }

        public string? Description { get; set; } = "";  

        [Required(ErrorMessage = "La fecha es obligatoria")]
        public DateTime Date { get; set; }
    }
}
