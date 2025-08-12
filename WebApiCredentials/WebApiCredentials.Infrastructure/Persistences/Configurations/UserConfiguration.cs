using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApiCredentials.Domain.Entities;

namespace WebApiCredentials.Infrastructure.Persistences.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.Property(e => e.Id).HasColumnName("UserID");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Address).HasMaxLength(250);

            builder.Property(e => e.AuthType).HasMaxLength(255);

            builder.Property(e => e.Email).HasMaxLength(50);

            builder.Property(e => e.Image).HasMaxLength(255);

            builder.Property(e => e.LastName1)
                .HasMaxLength(50)
                .HasColumnName("Last_name1");

            builder.Property(e => e.LastName2)
                .HasMaxLength(50)
                .HasColumnName("Last_name2");

            builder.Property(e => e.Movil).HasMaxLength(50);

            builder.Property(e => e.NumDocument).HasMaxLength(50);

            builder.Property(e => e.Password).HasMaxLength(100);

            builder.Property(e => e.Telephone).HasMaxLength(50);

            builder.Property(e => e.UserName).HasMaxLength(255);
          
        }
    }
}
