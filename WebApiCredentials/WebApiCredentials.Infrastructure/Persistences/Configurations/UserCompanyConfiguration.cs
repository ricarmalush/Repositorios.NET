using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApiCredentials.Domain.Entities;

namespace WebApiCredentials.Infrastructure.Persistences.Configurations
{
    public class UserCompanyConfiguration : IEntityTypeConfiguration<UserCompany>
    {
        public void Configure(EntityTypeBuilder<UserCompany> builder)
        {
            builder.ToTable("UserCompany");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id).HasColumnName("UserCompanyID");

            builder.Property(e => e.UserId)
                .HasColumnName("UserID");

            builder.Property(e => e.CompanyId)
                .HasColumnName("CompanyID");

            builder.Property(e => e.DepartmentId)
                .HasColumnName("DepartmentID");

            builder.HasOne(d => d.Department)
                .WithMany(p => p.UserCompanies)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_UserCompany_DepartmentID");

            builder.HasOne(d => d.User)
                .WithMany(p => p.UserCompanies)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_UserCompany_UserID");
        }
    }
}
