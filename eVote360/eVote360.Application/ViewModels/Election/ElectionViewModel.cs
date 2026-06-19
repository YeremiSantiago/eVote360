using eVote360.Domain.Common.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace eVote360.Application.ViewModels.Election
{
    public class ElectionViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Nombre")]
        public string Name { get; set; }

        [Display(Name = "Descripción")]
        public string Description { get; set; }

        [Display(Name = "Fecha")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Display(Name = "Estado")]
        public StateElection StateElection { get; set; }

        [Display(Name = "Activo")]
        public bool ActiveState { get; set; }

        [Display(Name = "Total de Partidos")]
        public int TotalParties { get; set; }

        [Display(Name = "Total de Puestos")]
        public int TotalPositions { get; set; }

        [Display(Name = "Total de Votos")]
        public int TotalVotes { get; set; }

        [Display(Name = "Total de Votantes")]
        public int TotalVoters { get; set; }

        public string GetStateClass()
        {
            return StateElection switch
            {
                StateElection.Pending => "bg-warning",
                StateElection.Inprogress => "bg-success",
                StateElection.Completed => "bg-info",
                StateElection.Canceled => "bg-danger",
                _ => "bg-secondary"
            };
        }

        public string GetStateName()
        {
            return StateElection switch
            {
                StateElection.Pending => "Pendiente",
                StateElection.Inprogress => "En progreso",
                StateElection.Completed => "Completado",
                StateElection.Canceled => "Cancelado",
                _ => "Desconocido"
            };
        }
    }
}
