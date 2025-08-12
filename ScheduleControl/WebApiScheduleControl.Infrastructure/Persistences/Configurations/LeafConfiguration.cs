using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApiScheduleControl.Domain.Entities;

namespace WebApiScheduleControl.Infrastructure.Persistences.Configurations
{
    public class LeafConfiguration : IEntityTypeConfiguration<Leaf>
    {
        public void Configure(EntityTypeBuilder<Leaf> builder)
        {
            builder.ToTable(" Leafs");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
               .HasColumnName(" LeafID");

            builder.Property(e => e.EndDate).HasColumnType("date");

            builder.Property(e => e.StartDate).HasColumnType("date");

            builder.Property(e => e.Status).HasMaxLength(50);
        }
    }
}
