using SigningDoc.Domain.Common;

namespace SigningDoc.Domain.Entities
{
    public class WorkflowStep : BaseAuditableEntity, ITenantEntity
    {
        public string TenantId { get; set; } = string.Empty;
        public Guid DocumentId { get; set; }
        public int SequenceOrder { get; set; } // Step 1, Step 2, etc.
        public string SignerEmail { get; set; } = string.Empty;
        public string SignerName { get; set; } = string.Empty;
        public bool HasSigned { get; set; }
        public DateTime? SignedAt { get; set; }
        public string? ExternalSignatureId { get; set; } // DocuSign Envelope/Recipient ID

        public Document Document { get; set; } = null!;
    }
}
