using eVote360.Domain.Common.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Dtos.AllianceRequest
{
    public class RespondAllianceRequestDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "La respuesta es obligatoria")]
        public StateAlliance Response { get; set; }

        public string Comments { get; set; }

    }
}
