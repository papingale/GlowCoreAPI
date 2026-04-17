using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Mvc;

namespace GlowCoreAPI.DependencyInjection
{
    public static class ApiRegistration
    {
        public static IServiceCollection AddApi(this IServiceCollection services)
        {
            // =========================
            // Controllers
            // =========================
            services.AddControllers(options =>
            {
                // Global filters can be added here
                // options.Filters.Add<DataValidationExceptionFilter>();
            });

            // =========================
            // API Versioning
            // =========================
            services.AddApiVersioning(options =>
            {
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.ReportApiVersions = true;
            });

            services.AddVersionedApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            });

            // =========================
            // Swagger / OpenAPI
            // =========================
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();
            services.AddOpenApi();

            // =========================
            // API Behavior Options
            // =========================
            services.Configure<ApiBehaviorOptions>(options =>
            {
                // Disable default model validation response if using custom validation
                options.SuppressModelStateInvalidFilter = true;
            });

            return services;
        }
    }
}
