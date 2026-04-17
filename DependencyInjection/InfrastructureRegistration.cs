using GlowCoreAPI.Infrastructure.Persistence;
using GlowCoreAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace GlowCoreAPI.DependencyInjection
{
    public static class InfrastructureRegistration
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContextFactory<GlowCoreAPIContext>(options =>
            {
                options.UseSqlServer(
                    configuration.GetConnectionString("GlowCoreAPIContext"),
                    sql => sql.EnableRetryOnFailure());
            });

            return services;
        }
    }
}
