using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SigningDoc.Domain.Entities;

namespace SigningDoc.Infrastructure.Configurations
{
    public class DocumentConfiguration : IEntityTypeConfiguration<Document>
    {
        public void Configure(EntityTypeBuilder<Document> builder)
        {
            builder.ToTable("Documents");

            // Primary Key
            builder.HasKey(d => d.Id);

            // Properties
            builder.Property(d => d.TenantId)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(d => d.Title)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(d => d.FilePath)
                .IsRequired()
                .HasMaxLength(1000);

            // Save Enums as strings or ints (ints are faster, strings are human-readable in DB)
            builder.Property(d => d.Status)
                .HasConversion<int>()
                .IsRequired();

            // Relationships
            builder.HasMany(d => d.WorkflowSteps)
                .WithOne(w => w.Document)
                .HasForeignKey(w => w.DocumentId)
                .OnDelete(DeleteBehavior.Cascade); // Deleting a document automatically wipes its steps

            // Indexes for performance (Multi-tenant queries will always search by TenantId)
            builder.HasIndex(d => d.TenantId);
        }
    }
}