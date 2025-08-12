using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApiScheduleControl.Domain.Entities;

namespace WebApiScheduleControl.Infrastructure.Persistences.Configurations
{
    public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.ToTable(" Notifications");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
               .HasColumnName(" NotificationID");

            builder.Property(e => e.Message).HasMaxLength(500);

            builder.Property(e => e.SendDate).HasColumnType("datetime");
        }
    }
}
