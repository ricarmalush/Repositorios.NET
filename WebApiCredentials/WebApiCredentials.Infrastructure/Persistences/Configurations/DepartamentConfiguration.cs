using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApiCredentials.Domain.Entities;

namespace WebApiCredentials.Infrastructure.Persistences.Configurations
{
    public class DepartamentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.ToTable("Departaments");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
               .HasColumnName("DepartamentID");

            builder.Property(e => e.Name).HasMaxLength(100);
        }
    }
}
