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
    public class ElectionPositionConfiguration : IEntityTypeConfiguration<ElectionPosition>
    {
        public void Configure(EntityTypeBuilder<ElectionPosition> builder)
        {
            builder.HasKey(e => e.Id);

            builder.HasOne(x => x.Election).WithMany(x => x.ElectionPositions).HasForeignKey(x => x.ElectionId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.ElectivePosition).WithMany(x => x.ElectionPositions).HasForeignKey(x => x.PositionId).OnDelete(DeleteBehavior.Restrict);

            builder.ToTable("ElectionPositions");
        }
    }
}
