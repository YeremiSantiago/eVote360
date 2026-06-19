using eVote360.Domain.Entities;
using eVote360.Domain.Interfaces;
using eVote360.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Persistence.Repositories
{
    public class ElectionCandidateRepository : GenericRepository<ElectionCandidate>, IElectionCandidateRepository
    {
        public ElectionCandidateRepository(AppDbContext context) : base(context)
        {
        }
    }
}
