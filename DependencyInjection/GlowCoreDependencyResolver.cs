using GlowCoreAPI.Models;
using GlowCoreAPI.Services.Subjectivity;
using GlowCoreAPI.Services.SubjectivityHead;
using GlowCoreAPI.Services.SubjectivityHistory;
using GlowCoreAPI.Services.SubjectivityHistoryView;
using GlowCoreAPI.Services.SubjectivityView;
using GlowCoreAPI.Services.Tenant;
using GlowCoreAPI.Utils;
using GlowCoreJsonQuery.Helper;
using GlowCoreJsonQuery.Service;
using Microsoft.Extensions.DependencyInjection;
using GlowCoreAPI.Domain.Interfaces;
using GlowCoreAPI.Infrastructure.Mapping;
using GlowCoreAPI.Infrastructure.Persistence;
using GlowCoreAPI.Infrastructure.Querying;
using GlowCoreAPI.Shared.Interfaces;
using GlowCoreAPI.Domain;
namespace GlowCoreAPI.DependencyInjection
{  

    public static class GlowCoreDependencyResolver
    {
        public static void RegisterGlowCoreDependencies(IServiceCollection services)
        {


            // =========================
            // Adapters (REGISTER FIRST)
            // =========================

            services.AddScoped<IAdapter<SubjectivityHistoryViewDto, SubjectivityHistoryViewEntity>, SubjectivityHistoryViewAdapter>();
            


            // =========================
            // Generic infrastructure
            // =========================

            services.AddScoped(typeof(SqlQueryService<,>), typeof(SqlQueryService<,>));

            services.AddScoped(typeof(IJsonQueryService<,>), typeof(JsonQueryService<,>));



            // =========================
            // QueryingDefinition registrations
            // =========================
           
            QueryingDefinitionDataServiceRegistrator<SubjectivityDto, SubjectivityEntity, int, GlowCoreAPIContext, SubjectivityAdapter>.RegisterWith<ISubjectivityService, SubjectivityService, SubjectivityFieldMapper>(services);
            QueryingDefinitionDataServiceRegistrator<SubjectivityHistoryDto, SubjectivityHistoryEntity, int, GlowCoreAPIContext, SubjectivityHistoryAdapter>.RegisterWith<ISubjectivityHistoryService, SubjectivityHistoryService, SubjectivityHistoryFieldMapper>(services);
            QueryingDefinitionDataServiceRegistrator<SubjectivityHeadDto, SubjectivityHeadEntity, int, GlowCoreAPIContext, SubjectivityHeadAdapter>.RegisterWith<ISubjectivityHeadService, SubjectivityHeadService, SubjectivityHeadFieldMapper>(services);
            QueryingDefinitionDataServiceRegistrator<SubjectivityViewDto, SubjectivityViewEntity, int, GlowCoreAPIContext, SubjectivityViewAdapter>.RegisterWith<ISubjectivityViewService, SubjectivityViewService, SubjectivityViewFieldMapper>(services);

            QueryingDefinitionDataServiceRegistrator<TenantDto, TenantEntity, int, GlowCoreAPIContext, TenantAdapter>.RegisterWith<ITenantService, TenantService, TenantFieldMapper>(services);



            // =========================
            // View services (pattern)
            // =========================
            services.AddScoped<ITypedFieldMapper<SubjectivityHistoryViewDto, SubjectivityHistoryViewEntity>, SubjectivityHistoryViewFieldMapper>();
            services.AddScoped<ISqlQueryExecutor<SubjectivityHistoryViewEntity>, DynamicGuidDbContextSqlQueryExecutor<SubjectivityHistoryViewEntity, GlowCoreAPIContext>>();
            
            // =========================
            // Domain services
            // =========================
            //services.AddSingleton<KeyVaultService>();
           
            services.AddScoped<ISubjectivityService, SubjectivityService>();
            services.AddScoped<ISubjectivityHeadService, SubjectivityHeadService>();
            services.AddScoped<ISubjectivityHistoryService, SubjectivityHistoryService>();
            services.AddScoped<ISubjectivityHistoryViewService, SubjectivityHistoryViewService>();
            services.AddScoped<ISubjectivityViewService, SubjectivityViewService>();           
            services.AddScoped<ISubjectivityHistoryViewService, SubjectivityHistoryViewService>();
            services.AddScoped<ITenantService, TenantService>();

        }
    }

}
