using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApiCredentials.Domain.Entities;

namespace WebApiCredentials.Infrastructure.Persistences.Configurations
{
    public class DocumentTypeConfiguration : IEntityTypeConfiguration<DocumentType>
    {
        public void Configure(EntityTypeBuilder<DocumentType> builder)
        {
            builder.ToTable("DocumentType");

            builder.HasKey(dt => dt.Id);

            builder.Property(dt => dt.Id).HasColumnName("DocumentTypeID");
            builder.Property(dt => dt.Code).HasColumnName("Code");
            builder.Property(dt => dt.Abbreviation).HasColumnName("Abbreviation");

            builder.HasMany(dt => dt.Companies)
                   .WithOne(c => c.DocumentType)
                   .HasForeignKey(c => c.DocumentTypeId)
                   .OnDelete(DeleteBehavior.Restrict)
                   .HasConstraintName("FK_Company_DocumentTypeID");

        }
    }
}