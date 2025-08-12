using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApiCredentials.Domain.Entities;

namespace WebApiCredentials.Infrastructure.Persistences.Configurations
{
    public class MenuRoleConfiguration : IEntityTypeConfiguration<MenuRole>
    {
        public void Configure(EntityTypeBuilder<MenuRole> builder)
        {
            builder.HasKey(e => e.MenuId)
            .HasName("PK_MenuRolID");
            builder.ToTable("MenuRole");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id).HasColumnName("MenuRolID");

            builder.Property(e => e.MenuId).HasColumnName("MenuID");

            builder.Property(e => e.RoleId).HasColumnName("RoleID");

            builder.HasOne(d => d.Menu)
                .WithMany(p => p.MenuRoles)
                .HasForeignKey(d => d.MenuId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MenuRole_MenuID");

            builder.HasOne(d => d.Role)
                .WithMany(p => p.MenuRoles)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MenuRole_RoleID");

            builder.Ignore(e => e.Name);
        }
    }
}
