using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.ViewModels.AllianceRequest
{
    public class CreateAllianceRequestViewModel
    {
        [Required(ErrorMessage = "El partido solicitado es obligatorio")]
        [Display(Name = "Partido a solicitar alianza")]
        public int RequestedPartyId { get; set; }

        [StringLength(500, ErrorMessage = "Los comentarios no pueden tener más de 500 caracteres")]
        [Display(Name = "Comentarios (opcional)")]
        public string Comments { get; set; }

       
        public List<PartyDropdownItem> AvailableParties { get; set; } = new List<PartyDropdownItem>();

        public class PartyDropdownItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Acronym { get; set; }
        }
    }
}
