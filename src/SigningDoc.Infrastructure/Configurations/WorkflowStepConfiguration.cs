using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SigningDoc.Domain.Entities;

namespace SigningDoc.Infrastructure.Configurations
{
    public class WorkflowStepConfiguration : IEntityTypeConfiguration<WorkflowStep>
    {
        public void Configure(EntityTypeBuilder<WorkflowStep> builder)
        {
            builder.ToTable("WorkflowSteps");

            // Primary Key
            builder.HasKey(w => w.Id);

            // Properties
            builder.Property(w => w.TenantId)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(w => w.SequenceOrder)
                .IsRequired();

            builder.Property(w => w.SignerEmail)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(w => w.SignerName)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(w => w.HasSigned)
                .HasDefaultValue(false);

            builder.Property(w => w.SignedAt)
                .IsRequired(false);

            builder.Property(w => w.ExternalSignatureId)
                .HasMaxLength(250)
                .IsRequired(false);

            // Indexes
            builder.HasIndex(w => w.TenantId);
            builder.HasIndex(w => new { w.DocumentId, w.SequenceOrder }).IsUnique();
        }
    }
}
