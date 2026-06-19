
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.ViewModels.Election
{
    public class ElectionActionViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Nombre")]
        public string Name { get; set; } = "";

        [Display(Name = "Descripción")]
        public string Description { get; set; } = "";

        [Display(Name = "Fecha")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Display(Name = "Total de Puestos")]
        public int TotalPositions { get; set; }

        [StringLength(500, ErrorMessage = "El comentario no puede tener más de 500 caracteres")]
        [Display(Name = "Comentario")]
        public string? Comment { get; set; } = "";
    }
}
