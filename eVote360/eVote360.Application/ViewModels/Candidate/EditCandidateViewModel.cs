using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.ViewModels.Candidate
{
    public class EditCandidateViewModel : IValidatableObject
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede tener más de 100 caracteres")]
        [Display(Name = "Nombre")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "El apellido es obligatorio")]
        [StringLength(100, ErrorMessage = "El apellido no puede tener más de 100 caracteres")]
        [Display(Name = "Apellido")]
        public string LastName { get; set; }

        [Display(Name = "Nueva Foto")]
        public IFormFile? NewPhoto { get; set; }

        [Display(Name = "Foto Actual")]
        public string CurrentPhotoUrl { get; set; }

        [Display(Name = "¿Cambiar foto?")]
        public bool ChangePhoto { get; set; }

        public bool ActiveState { get; set; }

        public List<CandidatePartyInfo> Parties { get; set; } = new List<CandidatePartyInfo>();

      
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (ChangePhoto && NewPhoto == null)
            {
                yield return new ValidationResult(
                    "Debe seleccionar una nueva foto cuando marque la opción 'Cambiar foto'",
                    new[] { nameof(NewPhoto) });
            }
        }

        public class CandidatePartyInfo
        {
            public int PartyId { get; set; }
            public string PartyName { get; set; }
            public string PartyAcronym { get; set; }
            public int? AssignedPositionId { get; set; }
            public string AssignedPositionName { get; set; }
        }
    }
}
