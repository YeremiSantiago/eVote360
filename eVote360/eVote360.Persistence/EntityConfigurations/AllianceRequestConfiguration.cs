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
    public class AllianceRequestConfiguration : IEntityTypeConfiguration<AllianceRequest>
    {
        public void Configure(EntityTypeBuilder<AllianceRequest> builder) {

            builder.HasKey(x => x.Id);

            builder.Property(a => a.RequestDate).IsRequired();

            builder.Property(a => a.ActiveState).IsRequired().HasDefaultValue(false);

            builder.Property(a => a.StateAlliance)
                .IsRequired()
                .HasDefaultValue(Domain.Common.Enums.StateAlliance.Pending);

            builder.HasOne(a => a.RequestingParty)
                .WithMany(p => p.SentAllianceRequests)
                .HasForeignKey(a => a.RequestingPartyId)
                .OnDelete(DeleteBehavior.Restrict); 

            builder.HasOne(a => a.RequestedParty)
                .WithMany(p => p.ReceivedAllianceRequests)
                .HasForeignKey(a => a.RequestedPartyId)
                .OnDelete(DeleteBehavior.Restrict); 

            builder.ToTable("AllianceRequests");
        }
    } 
}
