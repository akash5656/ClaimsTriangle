using ClaimsTriangle.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace ClaimsTriangle.Infrastructure.Registration
{
    public static class InfraRegistration
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddScoped<ICsvReaderService, CsvReaderService>();
            services.AddScoped<ICsvWriter,CsvWriterService>();
            return services;
        }
    }
}
