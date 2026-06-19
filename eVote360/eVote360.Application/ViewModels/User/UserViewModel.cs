using eVote360.Domain.Common.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.ViewModels.User
{
    public class UserViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Nombre")]
        public string FirstName { get; set; }

        [Display(Name = "Apellido")]
        public string LastName { get; set; }

        [Display(Name = "Email")]
        public string Email { get; set; }

        [Display(Name = "Nombre de usuario")]
        public string UserName { get; set; }

        [Display(Name = "Rol")]
        public Role Role { get; set; }

        [Display(Name = "Estado")]
        public bool ActiveState { get; set; }

        public string RoleName => Role.ToString();

        public string FullName => $"{FirstName} {LastName}";
    }
}

