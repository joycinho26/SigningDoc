using Microsoft.EntityFrameworkCore;
using SigningDoc.Domain.Entities;
using SigningDoc.Infrastructure.Persistence.Context;
using SigningDoc.Infrastructure.Repositories.Interfaces;

namespace SigningDoc.Infrastructure.Repositories.Implementations
{
    public class DocumentRepository : GenericRepository<Document>, IDocumentRepository
    {
        public DocumentRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Document?> GetDocumentWithStepsAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Documents
                .Include(d => d.WorkflowSteps)
                .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
        }
    }
}
