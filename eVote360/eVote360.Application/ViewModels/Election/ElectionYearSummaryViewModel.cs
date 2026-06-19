using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.ViewModels.Election
{
    public class ElectionYearSummaryViewModel
    {
        [Display(Name = "Año")]
        [Required(ErrorMessage = "El año es obligatorio")]
        public int SelectedYear { get; set; }

        public List<int> AvailableYears { get; set; } = new List<int>();

        public List<ElectionSummaryItemViewModel> Elections { get; set; } = new List<ElectionSummaryItemViewModel>();

    }
}
