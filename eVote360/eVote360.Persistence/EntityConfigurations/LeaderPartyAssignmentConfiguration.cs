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
    public class LeaderPartyAssignmentConfiguration : IEntityTypeConfiguration<LeaderPartyAssignment>
    {
        public void Configure(EntityTypeBuilder<LeaderPartyAssignment> builder)
        {
            builder.HasKey(l => l.Id);

            builder.Property(l => l.AssignmentDate)
                .IsRequired();

            builder.Property(l => l.ActiveState)
                .IsRequired()
                .HasDefaultValue(false);


            builder.HasOne(l => l.User)
            .WithMany(u => u.LeaderPartyAssignments)
            .HasForeignKey(l => l.UserId)
            .OnDelete(DeleteBehavior.Restrict);

             builder.HasOne(l => l.PoliticalParty)
            .WithMany(p => p.LeaderPartyAssignments)
            .HasForeignKey(l => l.PartyId)
            .OnDelete(DeleteBehavior.Restrict);
    
            builder.ToTable("LeaderPartyAssignments");

        }
    }
}
