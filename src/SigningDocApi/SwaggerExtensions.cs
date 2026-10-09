using Microsoft.OpenApi;

namespace SigningDocApi
{
    public static class SwaggerExtensions
    {
        public static IServiceCollection AddSwagger(this IServiceCollection services)
        {
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo { Title = "SigningDoc API", Version = "v1" });

                options.AddSecurityDefinition("TenantId", new OpenApiSecurityScheme
                {
                    Name = "X-Tenant-ID",
                    Type = SecuritySchemeType.ApiKey,
                    In = ParameterLocation.Header,
                    Description = "Enter your isolated workspace tenant identifier (e.g., tenant-a)"
                });

                options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecuritySchemeReference("TenantId", document),
                        new List<string>()
                    }
                });
            });

            return services;
        }
    }
}