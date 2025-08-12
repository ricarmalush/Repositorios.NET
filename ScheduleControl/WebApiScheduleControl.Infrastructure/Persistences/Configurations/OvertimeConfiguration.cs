using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApiScheduleControl.Domain.Entities;

namespace WebApiScheduleControl.Infrastructure.Persistences.Configurations
{
    public class OvertimeConfiguration : IEntityTypeConfiguration<OverTime>
    {
        public void Configure(EntityTypeBuilder<OverTime> builder)
        {
            builder.ToTable("Overtime"); // Sin espacio inicial o final

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                   .HasColumnName("OvertimeID"); // Sin espacio inicial o final

            builder.Property(e => e.Date).HasColumnType("date");

            builder.Property(e => e.Hours).HasColumnType("decimal(5, 2)");

            builder.Property(e => e.Reason).HasMaxLength(500);
        }
    }

}
