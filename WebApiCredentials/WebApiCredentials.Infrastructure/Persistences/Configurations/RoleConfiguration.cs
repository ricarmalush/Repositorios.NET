using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;
using WebApiCredentials.Domain.Entities;

namespace WebApiCredentials.Infrastructure.Persistences.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.ToTable("Role");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
               .HasColumnName("RoleID");

            builder.Property(e => e.Name).HasMaxLength(100);

        }
    }
}
