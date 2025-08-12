using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApiScheduleControl.Domain.Entities;

namespace WebApiScheduleControl.Infrastructure.Persistences.Configurations
{
    public class HolidayConfiguration : IEntityTypeConfiguration<Holiday>
    {
        public void Configure(EntityTypeBuilder<Holiday> builder)
        {
            builder.ToTable("Holidays");  // Corregir el nombre de la tabla sin espacios adicionales

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id).HasColumnName("HolidayID");  // Corregir el nombre de la columna sin espacio inicial

            builder.Property(e => e.HolidayDate).HasColumnType("date");

            builder.Property(e => e.HolidayName).HasMaxLength(200);
        }
    }
}