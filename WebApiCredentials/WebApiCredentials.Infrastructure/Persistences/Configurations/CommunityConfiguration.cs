using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApiCredentials.Domain.Entities;

namespace WebApiCredentials.Infrastructure.Persistences.Configurations
{
    public class CommunityConfiguration : IEntityTypeConfiguration<Community>
    {
        public void Configure(EntityTypeBuilder<Community> builder)
        {
            builder.ToTable("Communities");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
               .HasColumnName("CommunityID");

            builder.Property(e => e.Name).HasMaxLength(100);

            builder.Property(e => e.ProvinceId).HasColumnName("ProvinceID");

            builder.HasOne(d => d.Province)
                .WithMany(p => p.Communities)
                .HasForeignKey(d => d.ProvinceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Community_ProvinceID");
        }
    }
}
