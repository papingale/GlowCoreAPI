
using Microsoft.EntityFrameworkCore;
using GlowCoreJsonQuery.Helper;
using GlowCoreJsonQuery.Service;
using GlowCoreAPI.Infrastructure.Mapping;
using Microsoft.Extensions.DependencyInjection;
using GlowCoreAPI.Domain.Interfaces;
using GlowCoreAPI.Utils;
using GlowCoreAPI.Infrastructure.Querying;
using GlowCoreAPI.Shared.Interfaces;
using GlowCoreAPI.Infrastructure.Persistence.Repositories;
using GlowCoreAPI.Application.Interface;
public static class QueryingDefinitionDataServiceExtensions
{
    /// <summary>
    /// Registers QueryingDefinitionData services using the generic registrator.
    /// </summary>
    public static IServiceCollection AddQueryingDefinitionDataServices
        <TBusinessObject, TDatabaseObject, TKey, TContext, TAdapter>(
            this IServiceCollection services)
        where TDatabaseObject : class, IDatabaseObject<TKey>, new()
        where TBusinessObject : class, IBusinessObject<TKey>, new()
        where TContext : DbContext
        where TAdapter : class, IAdapter<TBusinessObject, TDatabaseObject>
    {
        return QueryingDefinitionDataServiceRegistrator
            <TBusinessObject, TDatabaseObject, TKey, TContext, TAdapter>
            .Register(services);
    }

    /// <summary>
    /// Registers custom service implementation.
    /// </summary>
    public static IServiceCollection AddQueryingDefinitionDataServices
        <TBusinessObject, TDatabaseObject, TKey, TContext, TAdapter, TIService, TService>(
            this IServiceCollection services)
        where TDatabaseObject : class, IDatabaseObject<TKey>, new()
        where TBusinessObject : class, IBusinessObject<TKey>, new()
        where TContext : DbContext
        where TAdapter : class, IAdapter<TBusinessObject, TDatabaseObject>
        where TIService : IQueryingDefinitionDataService<TBusinessObject, TKey>
        where TService : QueryingDefinitionDataService<TBusinessObject, TDatabaseObject, TKey, TContext>, TIService
    {
        return QueryingDefinitionDataServiceRegistrator
            <TBusinessObject, TDatabaseObject, TKey, TContext, TAdapter>
            .RegisterWith<TIService, TService>(services);
    }

    /// <summary>
    /// Registers services with a field mapper (Linq2SQL mode).
    /// </summary>
    public static IServiceCollection AddQueryingDefinitionDataServicesWithMapper
        <TBusinessObject, TDatabaseObject, TKey, TContext, TAdapter, TFieldMapper>(
            this IServiceCollection services)
        where TDatabaseObject : class, IDatabaseObject<TKey>, new()
        where TBusinessObject : class, IBusinessObject<TKey>, new()
        where TContext : DbContext
        where TAdapter : class, IAdapter<TBusinessObject, TDatabaseObject>
        where TFieldMapper : class, ITypedFieldMapper<TBusinessObject, TDatabaseObject>
    {
        return QueryingDefinitionDataServiceRegistrator
            <TBusinessObject, TDatabaseObject, TKey, TContext, TAdapter>
            .RegisterWith<TFieldMapper>(services);
    }

    /// <summary>
    /// Registers services with custom service + field mapper.
    /// </summary>
    public static IServiceCollection AddQueryingDefinitionDataServicesWithMapper
        <TBusinessObject, TDatabaseObject, TKey, TContext, TAdapter, TIService, TService, TFieldMapper>(
            this IServiceCollection services)
        where TDatabaseObject : class, IDatabaseObject<TKey>, new()
        where TBusinessObject : class, IBusinessObject<TKey>, new()
        where TContext : DbContext
        where TAdapter : class, IAdapter<TBusinessObject, TDatabaseObject>
        where TIService : IQueryingDefinitionDataService<TBusinessObject, TKey>
        where TService : QueryingDefinitionDataService<TBusinessObject, TDatabaseObject, TKey, TContext>, TIService
        where TFieldMapper : class, ITypedFieldMapper<TBusinessObject, TDatabaseObject>
    {
        return QueryingDefinitionDataServiceRegistrator
            <TBusinessObject, TDatabaseObject, TKey, TContext, TAdapter>
            .RegisterWith<TIService, TService, TFieldMapper>(services);
    }
}
    public static class QueryingDefinitionDataServiceRegistrator
    <TBusinessObject, TDatabaseObject, TKey, TContext, TAdapter>
    where TDatabaseObject : class, IDatabaseObject<TKey>, new()
    where TBusinessObject : class, IBusinessObject<TKey>, new()
    where TContext : DbContext
    where TAdapter : class, IAdapter<TBusinessObject, TDatabaseObject>
{
    // ----------------------------------------------------------------------
    // DEFAULT REGISTRATION
    // ----------------------------------------------------------------------
    public static IServiceCollection Register(IServiceCollection services)
    {
        RegisterCrudRepository(services);
        RegisterAdapter(services);
        RegisterDefaultService(services);

        services.AddScoped<IJsonQueryService<TBusinessObject, TKey>,
            AllRecordsJsonQueryService<TBusinessObject, TDatabaseObject, TContext, TKey>>();

        return services;
    }

    // ----------------------------------------------------------------------
    // Register custom TIService / TService
    // ----------------------------------------------------------------------
    public static IServiceCollection RegisterWith<TIService, TService>(IServiceCollection services)
        where TIService : IQueryingDefinitionDataService<TBusinessObject, TKey>
        where TService : QueryingDefinitionDataService<TBusinessObject, TDatabaseObject, TKey, TContext>, TIService
    {
        RegisterCrudRepository(services);
        RegisterAdapter(services);

       // services.AddScoped<TIService, TService>();

        services.AddScoped<IJsonQueryService<TBusinessObject, TKey>,
            AllRecordsJsonQueryService<TBusinessObject, TDatabaseObject, TContext, TKey>>();

        return services;
    }

    // ----------------------------------------------------------------------
    // Register with FieldMapper (Linq2SQL mode)
    // ----------------------------------------------------------------------
    public static IServiceCollection RegisterWith<TFieldMapper>(IServiceCollection services)
        where TFieldMapper : class, ITypedFieldMapper<TBusinessObject, TDatabaseObject>
    {
        RegisterCrudRepository(services);
        RegisterAdapter(services);
        RegisterDefaultService(services);

        services.AddScoped<IJsonQueryService<TBusinessObject, TKey>,
            Linq2SqlJsonQueryService<TBusinessObject, TDatabaseObject, TContext, TKey>>();

        services.AddScoped<ITypedFieldMapper<TBusinessObject, TDatabaseObject>, TFieldMapper>();

        services.AddScoped<ISqlQueryExecutor<TDatabaseObject>,
            DbContextSqlQueryExecutor<TDatabaseObject, TContext>>();

        return services;
    }

    // ----------------------------------------------------------------------
    // Full custom registration with TService + TFieldMapper
    // ----------------------------------------------------------------------
    public static IServiceCollection RegisterWith<TIService, TService, TFieldMapper>(IServiceCollection services)
        where TIService : IQueryingDefinitionDataService<TBusinessObject, TKey>
        where TService : QueryingDefinitionDataService<TBusinessObject, TDatabaseObject, TKey, TContext>, TIService
        where TFieldMapper : class, ITypedFieldMapper<TBusinessObject, TDatabaseObject>
    {
        RegisterCrudRepository(services);
        RegisterAdapter(services);

       // services.AddScoped<TIService, TService>();

        services.AddScoped<IJsonQueryService<TBusinessObject, TKey>,
            Linq2SqlJsonQueryService<TBusinessObject, TDatabaseObject, TContext, TKey>>();

        services.AddScoped<ITypedFieldMapper<TBusinessObject, TDatabaseObject>, TFieldMapper>();

        services.AddScoped<ISqlQueryExecutor<TDatabaseObject>,
            DbContextSqlQueryExecutor<TDatabaseObject, TContext>>();

        return services;
    }

    // ----------------------------------------------------------------------
    // INTERNAL HELPERS
    // ----------------------------------------------------------------------
    private static void RegisterDefaultService(IServiceCollection services)
    {
        services.AddScoped<IQueryingDefinitionDataService<TBusinessObject, TKey>,
            QueryingDefinitionDataService<TBusinessObject, TDatabaseObject, TKey, TContext>>();
    }

    private static void RegisterCrudRepository(IServiceCollection services)
    {
        services.AddScoped<ICrudRepository<TDatabaseObject, TKey>,
            CrudRepository<TDatabaseObject, TKey>>();
    }

    private static void RegisterAdapter(IServiceCollection services)
    {
        services.AddScoped<IAdapter<TBusinessObject, TDatabaseObject>, TAdapter>();
    }

    
}