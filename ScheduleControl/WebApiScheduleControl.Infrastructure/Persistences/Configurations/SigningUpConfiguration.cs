using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApiScheduleControl.Domain.Entities;

namespace WebApiScheduleControl.Infrastructure.Persistences.Configurations
{
    public class SigningUpConfiguration : IEntityTypeConfiguration<SigningUp>
    {
        public void Configure(EntityTypeBuilder<SigningUp> builder)
        {
            builder.ToTable("SigningUp");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasColumnName("SigningUpId");

            builder.Property(e => e.Cause).HasMaxLength(200);

            builder.Property(e => e.ClockCreateBy).HasMaxLength(100);

            builder.Property(e => e.Latitude);

            builder.Property(e => e.Longitude);

        }
    }
}
