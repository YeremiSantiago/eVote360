using System;
using System.ComponentModel.DataAnnotations;

namespace eVote360.Application.ViewModels.Election
{
    public class EditElectionViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la elección es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede tener más de 100 caracteres")]
        [Display(Name = "Nombre")]
        public string Name { get; set; }

        
        [StringLength(500, ErrorMessage = "La descripción no puede tener más de 500 caracteres")]
        [Display(Name = "Descripción")]
        public string? Description { get; set; } = "";

        [Required(ErrorMessage = "La fecha de la elección es obligatoria")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha")]
        public DateTime Date { get; set; }
    }
}
