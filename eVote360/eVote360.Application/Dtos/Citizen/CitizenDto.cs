using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Dtos.Citizen
{
    public class CitizenDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string IdCard { get; set; }
        public bool ActiveState { get; set; }
        public string FullName => $"{FirstName} {LastName}";

    }
}
