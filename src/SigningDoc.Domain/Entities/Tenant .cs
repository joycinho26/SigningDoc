using SigningDoc.Domain.Common;

namespace SigningDoc.Domain.Entities
{
    public class Tenant : BaseAuditableEntity
    {
        public string Identifier { get; set; } = string.Empty; // e.g., "tenant-a"
        public string Name { get; set; } = string.Empty;       // e.g., "Acme Corp"
        public bool IsActive { get; set; } = true;
    }
}