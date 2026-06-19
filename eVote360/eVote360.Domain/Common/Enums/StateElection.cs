using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Domain.Common.Enums
{
    public enum StateElection
    {
        Pending = 0,    // Pendiente
        Inprogress = 1, // En progreso
        Completed = 2,  // Completado
        Canceled = 3    // Cancelado
    }
}
