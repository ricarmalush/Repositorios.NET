using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApiCredentials.Domain.Entities;

namespace WebApiCredentials.Infrastructure.Persistences.Configurations
{
    public class CompanyConfiguration : IEntityTypeConfiguration<Company>
    {
        public void Configure(EntityTypeBuilder<Company> builder)
        {
            builder.ToTable("Company");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Id).HasColumnName("CompanyID");
            builder.Property(c => c.DocumentTypeId).HasColumnName("DocumentTypeID");
            builder.Property(c => c.CommunityId).HasColumnName("CommunityID");
            builder.Property(c => c.NumDocument).IsRequired();
            builder.Property(c => c.Address).IsRequired();
            builder.Property(c => c.Email).IsRequired();
            builder.Property(c => c.Fax).IsRequired();
            builder.Property(c => c.Telephone).IsRequired();

            // Configuración de la relación con DocumentType
            builder.HasOne(c => c.DocumentType)
                   .WithMany(dt => dt.Companies)
                   .HasForeignKey(c => c.DocumentTypeId)
                   .OnDelete(DeleteBehavior.Restrict)
                   .HasConstraintName("FK_Company_DocumentTypeID");

            // Configuración de la relación con Community
            builder.HasOne(c => c.Community)
                   .WithMany(com => com.Companies)
                   .HasForeignKey(c => c.CommunityId)
                   .OnDelete(DeleteBehavior.Restrict)
                   .HasConstraintName("FK_Company_CommunityID");

        }
    }
}
