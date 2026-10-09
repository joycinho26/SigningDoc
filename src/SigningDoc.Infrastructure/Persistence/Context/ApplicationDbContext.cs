using Microsoft.EntityFrameworkCore;
using SigningDoc.Domain.Common;
using SigningDoc.Domain.Entities;
using System.Reflection;
using Document = SigningDoc.Domain.Entities.Document;

namespace SigningDoc.Infrastructure.Persistence.Context
{
    public class ApplicationDbContext : DbContext
    {
        private readonly ITenantProvider _tenantProvider;
        private readonly string _currentTenantId;

        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options,
            ITenantProvider tenantProvider) : base(options)
        {
            _tenantProvider = tenantProvider;
            _currentTenantId = _tenantProvider.GetTenantId() ?? string.Empty;
        }

        public DbSet<Tenant> Tenants => Set<Tenant>();
        public DbSet<Document> Documents => Set<Document>();
        public DbSet<WorkflowStep> WorkflowSteps => Set<WorkflowStep>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            // Keep the Global Query Filter for absolute read isolation safety
            modelBuilder.Entity<Document>().HasQueryFilter(d => d.TenantId == _currentTenantId);
            modelBuilder.Entity<WorkflowStep>().HasQueryFilter(w => w.TenantId == _currentTenantId);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            string currentTenantId = _tenantProvider.GetTenantId()
            ?? throw new InvalidOperationException("Tenant identity context is missing.");

            foreach (var entry in ChangeTracker.Entries<ITenantEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    // Automated injection right before writing to DB to prevent mistakes
                    entry.Entity.TenantId = currentTenantId;
                }
            }

            foreach (var entry in ChangeTracker.Entries<BaseAuditableEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.LastModifiedAt = DateTime.UtcNow;
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }
    }
}
