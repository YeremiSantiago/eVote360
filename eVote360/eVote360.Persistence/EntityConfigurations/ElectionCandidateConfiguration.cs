using eVote360.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eVote360.Persistence.EntityConfigurations
{
    public class ElectionCandidateConfiguration : IEntityTypeConfiguration<ElectionCandidate>
    {
        public void Configure(EntityTypeBuilder<ElectionCandidate> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.ActiveState).IsRequired().HasDefaultValue(false);

            builder.HasOne(x => x.Election).WithMany(x => x.ElectionCandidates).HasForeignKey(x => x.ElectionId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.CandidateParty).WithMany(x => x.ElectionCandidates).HasForeignKey(x => x.CandidatePartyId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ElectionPosition).WithMany(x => x.ElectionCandidates).HasForeignKey(x => x.ElectionPositionId).OnDelete(DeleteBehavior.Restrict);

            builder.ToTable("ElectionCandidates");
        }
    }
}
