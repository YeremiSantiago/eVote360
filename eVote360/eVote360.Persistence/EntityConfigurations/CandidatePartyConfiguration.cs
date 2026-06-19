using eVote360.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eVote360.Persistence.EntityConfigurations
{
    public class CandidatePartyConfiguration : IEntityTypeConfiguration<CandidateParty>
    {
        public void Configure(EntityTypeBuilder<CandidateParty> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.ActiveState).IsRequired().HasDefaultValue(false);

            builder.HasOne(p => p.Candidate)
                   .WithMany(p => p.CandidateParties)
                   .HasForeignKey(p => p.CandidateId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.PoliticalParty)
                   .WithMany(p => p.CandidateParties)
                   .HasForeignKey(x => x.PartyId)
                   .OnDelete(DeleteBehavior.Restrict);

           
            builder.HasOne(p => p.ElectivePosition)
                   .WithMany(p => p.CandidateParties)
                   .HasForeignKey(x => x.PositionId)
                   .OnDelete(DeleteBehavior.Restrict)
                   .IsRequired(false);

            builder.ToTable("CandidateParties");
        }
    }
}
