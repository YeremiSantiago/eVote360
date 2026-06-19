using System;
using System.ComponentModel.DataAnnotations;

namespace eVote360.Application.ViewModels.Election
{
    public class CreateElectionViewModel
    {
        [Required(ErrorMessage = "El nombre de la elección es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede tener más de 100 caracteres")]
        [Display(Name = "Nombre de la elección")]
        public string Name { get; set; }

     
        [StringLength(500, ErrorMessage = "La descripción no puede tener más de 500 caracteres")]
        [Display(Name = "Descripción (opcional)")]
        public string? Description { get; set; } = "";

        [Required(ErrorMessage = "La fecha de la elección es obligatoria")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de realización")]
        public DateTime Date { get; set; } = DateTime.Today.AddDays(1);
    }
}
