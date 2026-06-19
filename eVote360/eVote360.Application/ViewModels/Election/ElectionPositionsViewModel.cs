using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.ViewModels.Election
{
    public class ElectionPositionsViewModel
    {
        public int ElectionId { get; set; }

        [Display(Name = "Nombre de la Elección")]
        public string ElectionName { get; set; }

        [Display(Name = "Fecha de la Elección")]
        [DataType(DataType.Date)]
        public System.DateTime ElectionDate { get; set; }

        public List<PositionItem> Positions { get; set; } = new List<PositionItem>();

        [Display(Name = "Puestos Disponibles")]
        public List<PositionItem> AvailablePositions { get; set; } = new List<PositionItem>();

        public class PositionItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public bool IsAssigned { get; set; }
            public int? ElectionPositionId { get; set; }
            public int TotalCandidates { get; set; }
        }
    }
}
