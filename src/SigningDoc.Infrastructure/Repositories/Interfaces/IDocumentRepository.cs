using SigningDoc.Domain.Entities;

namespace SigningDoc.Infrastructure.Repositories.Interfaces
{
    public interface IDocumentRepository : IGenericRepository<Document>
    {
        Task<Document?> GetDocumentWithStepsAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
