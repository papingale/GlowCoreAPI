namespace GlowCoreAPI.DependencyInjection
{
    public static class RepositoryRegistration
    {
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
           // services.AddScoped<ISubjectivityRepository, SubjectivityRepository>();
            //services.AddScoped<IAgentRepository, AgentRepository>();
            //services.AddScoped<IAssessmentRepository, AssessmentRepository>();

            return services;
        }
    }
}
