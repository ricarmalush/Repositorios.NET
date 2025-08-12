using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApiScheduleControl.Domain.Entities;

namespace WebApiScheduleControl.Infrastructure.Persistences.Configurations
{
    public class SendPushConfiguration : IEntityTypeConfiguration<SendPush>
    {
        public void Configure(EntityTypeBuilder<SendPush> builder)
        {
            builder.ToTable(" SendPushs");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
               .HasColumnName(" SendPushID");

            builder.Property(e => e.Device).HasMaxLength(100);

            builder.Property(e => e.SendDate).HasColumnType("datetime");

            builder.Property(e => e.SendMessage).HasMaxLength(1);

            builder.HasOne(d => d.Notification)
                .WithMany(p => p.SendPushes)
                .HasForeignKey(d => d.NotificationId)
                .HasConstraintName("FK__SendPush__Notifi__3D5E1FD2");
        }
    }
}
