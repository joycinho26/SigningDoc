using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SigningDoc.Domain.Common;
using SigningDoc.Infrastructure.Persistence.Context;
using SigningDoc.Infrastructure.Repositories.Implementations;
using SigningDoc.Infrastructure.Repositories.Interfaces;

namespace SigningDoc.Infrastructure
{
    public static class DependancyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                    options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IDocumentRepository, DocumentRepository>();
            services.AddHttpContextAccessor();
            services.AddScoped<ITenantProvider, HttpContextTenantProvider>();

            return services;
        }
    }
}
