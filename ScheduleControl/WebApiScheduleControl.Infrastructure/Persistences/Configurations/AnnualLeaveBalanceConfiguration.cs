using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApiScheduleControl.Domain.Entities;

namespace WebApiScheduleControl.Infrastructure.Persistences.Configurations
{
    public class AnnualLeaveBalanceConfiguration : IEntityTypeConfiguration<AnnualLeaveBalance>
    {
        public void Configure(EntityTypeBuilder<AnnualLeaveBalance> builder)
        {
            builder.ToTable("AnnualLeaveBalances");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
               .HasColumnName("AnnualLeaveBalanceID");

            // Configuran las propiedades para que no se mapee a una columna en la base de datos
            builder.Ignore(e => e.FullName);

            builder.Ignore(e => e.Users);
        }
    }
}
