using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace eVote360.Application.Dtos.Candidate
{
    public class UpdateCandidateDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "El apellido es obligatorio")]
        public string LastName { get; set; }

        public bool ChangePhoto { get; set; }
        public IFormFile NewPhoto { get; set; }
        public string CurrentPhotoUrl { get; set; }
        public bool ActiveState { get; set; }
    }
}
