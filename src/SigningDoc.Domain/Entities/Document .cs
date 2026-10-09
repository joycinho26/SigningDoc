using SigningDoc.Domain.Common;
using SigningDoc.Domain.Enums;

namespace SigningDoc.Domain.Entities
{
    public class Document : BaseAuditableEntity, ITenantEntity
    {
        public string TenantId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public DocumentStatus Status { get; set; } = DocumentStatus.Draft;
        public ICollection<WorkflowStep> WorkflowSteps { get; set; } = [];
    }
}
