using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eVote360.Application.Dtos.Candidate; 

namespace eVote360.Application.ViewModels.Candidate
{
    public class CandidateViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Nombre")]
        public string FirstName { get; set; }

        [Display(Name = "Apellido")]
        public string LastName { get; set; }

        [Display(Name = "Correo Electrónico")]
        public string Email { get; set; }

        [Display(Name = "Foto")]
        public string PhotoUrl { get; set; }

        [Display(Name = "Estado")]
        public bool ActiveState { get; set; }

        [Display(Name = "Nombre Completo")]
        public string FullName => $"{FirstName} {LastName}";

        [Display(Name = "Puesto Electivo")]
        public string PositionName { get; set; }

        public List<CandidatePartyInfo> Parties { get; set; } = new List<CandidatePartyInfo>();
    }
}
