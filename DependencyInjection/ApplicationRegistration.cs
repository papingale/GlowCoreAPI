namespace GlowCoreAPI.DependencyInjection
{
    public static class ApplicationRegistration
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            //// Commands
            //services.AddScoped<CreateSubjectivityUseCase>();
            //services.AddScoped<UpdateSubjectivityUseCase>();

            //// Queries
            //services.AddScoped<GetSubjectivityUseCase>();
            //services.AddScoped<QuerySubjectivityUseCase>();

            return services;
        }
    }
}
