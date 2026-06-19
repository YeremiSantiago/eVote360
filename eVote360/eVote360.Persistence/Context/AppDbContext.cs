using eVote360.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace eVote360.Persistence.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<AllianceRequest> AllianceRequests { get; set; }
        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<CandidateParty> CandidateParties { get; set; }
        public DbSet<Citizen> Citizens { get; set; }
        public DbSet<Election> Elections { get; set; }
        public DbSet<ElectionCandidate> ElectionCandidates { get; set; }
        public DbSet<ElectionPosition> ElectionPositions { get; set; }
        public DbSet<ElectivePosition> ElectivePositions { get; set; }
        public DbSet<LeaderPartyAssignment> LeaderPartyAssignments { get; set; }
        public DbSet<PoliticalParty> PoliticalParties { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Vote> Votes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }
    }
}
