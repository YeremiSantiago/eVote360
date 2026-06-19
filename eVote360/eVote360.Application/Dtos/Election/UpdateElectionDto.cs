using System;
using System.ComponentModel.DataAnnotations;

namespace eVote360.Application.Dtos.Election
{
    public class UpdateElectionDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Name { get; set; }

        public string? Description { get; set; } = "";

        [Required(ErrorMessage = "La fecha es obligatoria")]
        public DateTime Date { get; set; }
    }
}
