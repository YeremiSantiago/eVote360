using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Domain.Common.Enums
{
    public enum Role
    {
        [Display(Name = "Administrador")]
        Admin = 0,
        
        [Display(Name = "Dirigente Político")]
        PoliticalLeader = 1
    }
}
