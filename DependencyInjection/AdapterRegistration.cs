namespace GlowCoreAPI.DependencyInjection
{
    public static class AdapterRegistration
    {
        public static IServiceCollection AddAdapters(this IServiceCollection services)
        {
            //services.AddScoped<IAdapter<SubjectivityDto, Subjectivity>, SubjectivityAdapter>();
            //services.AddScoped<IAdapter<AgentDto, Agent>, AgentAdapter>();
            //services.AddScoped<IAdapter<AssessmentDto, Assessment>, AssessmentAdapter>();

            return services;
        }
    }
}
