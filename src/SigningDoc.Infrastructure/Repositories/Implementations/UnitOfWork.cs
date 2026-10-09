using SigningDoc.Infrastructure.Persistence.Context;
using SigningDoc.Infrastructure.Repositories.Interfaces;

namespace SigningDoc.Infrastructure.Repositories.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        public IDocumentRepository Documents { get; }

        public UnitOfWork(ApplicationDbContext context, IDocumentRepository documents)
        {
            _context = context;
            Documents = documents;
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
            => await _context.SaveChangesAsync(cancellationToken);

        public void Dispose()
        {
            _context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
