using eVote360.Domain.Common.Enums;
using eVote360.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eVote360.Persistence.EntityConfigurations
{
    public class ElectionConfiguration : IEntityTypeConfiguration<Election>
    {
        public void Configure(EntityTypeBuilder<Election> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(x => x.Name).IsRequired().HasMaxLength(50);

           
            builder.Property(x => x.Description)
                   .HasMaxLength(500)
                   .IsRequired(false);

            builder.Property(x => x.Date).IsRequired();

            builder.Property(x => x.StateElection).IsRequired()
                .HasDefaultValue(StateElection.Pending);

            builder.Property(x => x.ActiveState).IsRequired().HasDefaultValue(true);

            builder.ToTable("Elections");
        }
    }
}
