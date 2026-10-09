using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using SigningDoc.Application.Common;
using SigningDoc.Application.MappingProfile;
using SigningDoc.Application.Services;
using System.Reflection;

namespace SigningDoc.Application
{
    public static class DependancyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
            services.AddScoped<IStorageService, AzureBlobStorageService>();

            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.AddMaps(typeof(ConfigurationMappingProfile).Assembly);
            }, NullLoggerFactory.Instance);

            IMapper mapper = mapperConfig.CreateMapper();

            services.AddSingleton(mapper);

            return services;
        }
    }
}
