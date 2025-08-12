using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApiCredentials.Domain.Entities;

namespace WebApiCredentials.Infrastructure.Persistences.Configurations
{
    public class ProvinceConfiguration : IEntityTypeConfiguration<Province>
    {
        public void Configure(EntityTypeBuilder<Province> builder)
        {
            builder.ToTable("Province");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id).HasColumnName("ProvinceID");

            builder.Property(e => e.Name).HasMaxLength(100);

            builder.HasOne(d => d.Country)
                .WithMany(p => p.Provinces)
                .HasForeignKey(d => d.CountryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Province_CountryId")
                .IsRequired();
        }
    }
}
