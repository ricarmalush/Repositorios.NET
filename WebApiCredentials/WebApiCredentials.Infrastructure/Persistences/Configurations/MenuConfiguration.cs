using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApiCredentials.Domain.Entities;

namespace WebApiCredentials.Infrastructure.Persistences.Configurations
{
    public class MenuConfiguration : IEntityTypeConfiguration<Menu>
    {
        public void Configure(EntityTypeBuilder<Menu> builder)
        {
            builder.ToTable("Menu");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id).HasColumnName("MenuID");

            builder.Property(e => e.Icon).HasMaxLength(255);

            builder.Property(e => e.Name).HasMaxLength(100);

            builder.Property(e => e.Url).HasMaxLength(255);
        }
    }
}
