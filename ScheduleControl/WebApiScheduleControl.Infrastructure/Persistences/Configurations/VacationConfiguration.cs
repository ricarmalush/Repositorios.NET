using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApiScheduleControl.Domain.Entities;

namespace WebApiScheduleControl.Infrastructure.Persistences.Configurations
{
    public class VacationConfiguration : IEntityTypeConfiguration<Vacation>
    {
        public void Configure(EntityTypeBuilder<Vacation> builder)
        {
            builder.ToTable("Vacations");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
               .HasColumnName(" VacationID");

            builder.Property(e => e.EndDate).HasColumnType("date");

            builder.Property(e => e.StartDate).HasColumnType("date");

            // Configuran las propiedades para que no se mapee a una columna en la base de datos
            builder.Ignore(e => e.FullName);

            builder.Ignore(e => e.Users);
        }
    }
}
