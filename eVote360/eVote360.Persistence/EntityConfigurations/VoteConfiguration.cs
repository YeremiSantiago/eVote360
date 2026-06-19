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
    public class VoteConfiguration : IEntityTypeConfiguration<Vote>
    {
        public void Configure(EntityTypeBuilder<Vote> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.VoteNone).IsRequired().HasDefaultValue(false);

            builder.Property(x => x.VoteDate).IsRequired();

            builder.HasOne(x => x.Citizen).WithMany(x => x.Votes).HasForeignKey(x => x.CitizenId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Election).WithMany(x => x.Votes).HasForeignKey(x => x.ElectionId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ElectionCandidate).WithMany(x => x.Votes).HasForeignKey(x => x.ElectionCandidateId).OnDelete(DeleteBehavior.Restrict).IsRequired(false);

            builder.HasOne(x => x.ElectionPosition).WithMany(x => x.Votes).HasForeignKey(x => x.ElectionPositionId).OnDelete(DeleteBehavior.Restrict);


            builder.HasIndex(v => new { v.CitizenId, v.ElectionId, v.ElectionPositionId }).IsUnique().HasDatabaseName("IX_Vote_Citizen_Election_Position");

            builder.ToTable("Votes");


        }
    }
}
