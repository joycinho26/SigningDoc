namespace SigningDoc.Infrastructure.Repositories.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IDocumentRepository Documents { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
