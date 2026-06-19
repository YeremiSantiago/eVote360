using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Application.Dtos.Election
{
    public class ElectionYearSummaryDto
    {
        public int SelectedYear { get; set; }
        public List<int> AvailableYears { get; set; } = new List<int>();
        public List<ElectionSummaryItemDto> Elections { get; set; } = new List<ElectionSummaryItemDto>();

        public class ElectionSummaryItemDto
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public DateTime Date { get; set; }
            public int TotalParties { get; set; }
            public int TotalCandidates { get; set; }
            public int TotalVotes { get; set; }
            public string State { get; set; }
            public bool IsActive { get; set; }
        }
    }
}
