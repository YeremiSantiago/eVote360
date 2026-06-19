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
    public class PoliticalPartyConfiguration : IEntityTypeConfiguration<PoliticalParty>
    {
        public void Configure(EntityTypeBuilder<PoliticalParty> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.Description)
                .HasMaxLength(500);

            builder.Property(p => p.Acronym)
                .IsRequired()
                .HasMaxLength(10);

            builder.Property(p => p.LogoUrl)
                .HasMaxLength(255);

            builder.Property(p => p.ActiveState)
                .IsRequired()
                .HasDefaultValue(false);

            builder.HasIndex(p => p.Name)
            .IsUnique()
            .HasDatabaseName("IX_PoliticalParty_Name");

            builder.HasIndex(p => p.Acronym)
            .IsUnique()
            .HasDatabaseName("IX_PoliticalParty_Acronym");

            builder.ToTable("PoliticalParties");

        }
    }
}
