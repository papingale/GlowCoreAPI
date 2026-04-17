using GlowCoreAPI.Models;
using GlowCoreAPI.Utils;
using Microsoft.EntityFrameworkCore;
using GlowCoreJsonQuery;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.SqlClient;
using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Sort;
using GlowCoreAPI.Infrastructure.Persistence;
using GlowCoreAPI.Infrastructure.Mapping;
using GlowCoreAPI.Shared.Utilities;
using GlowCoreAPI.Domain;
using GlowCoreAPI.Domain.Interfaces;
using GlowCoreAPI.Shared.Interfaces;
namespace GlowCoreAPI.Services.Tenant
{
    public class TenantService : QueryingDefinitionDataService<GlowCoreAPI.Services.Tenant.TenantDto, TenantEntity, int, GlowCoreAPIContext>, ITenantService
    {
        private readonly IDbContextFactory<GlowCoreAPIContext> _dbContextScopeFactory;
        public TenantService(IDbContextFactory<GlowCoreAPIContext> dbContextScopeFactory,
            ICrudRepository<TenantEntity, int> repository,
            IAdapter<TenantDto, TenantEntity> adapter,
            IJsonQueryService<TenantDto,int> queryService)
            : base(dbContextScopeFactory, repository, adapter, queryService)
        {
            _dbContextScopeFactory = dbContextScopeFactory;
        }

        public new List<TenantDto> QueryAndSort(IQueryModel queryModel, SortModel sortModel)
        {
            List<TenantDto> activities = base.QueryAndSort(queryModel, sortModel);

            return activities;
        }

        public new List<IDictionary<string, object>> QuerySortAndSelect(IQueryModel queryModel, SortModel sortModel, string fields, bool distinct)
        {
            List<TenantDto> activities = QueryAndSort(queryModel, sortModel);
            List<IDictionary<string, object>> selected = FieldSelector<TenantDto>.Select(activities, fields, distinct).ToList();
            return selected;
        }


public void UpdateTenantId(Guid oldId, Guid newId)
    {
            using var context = _dbContextScopeFactory.CreateDbContext();
           // using var connection = context.Database.GetDbConnection();
            var rowsAffected = context.Database.ExecuteSqlRaw(
            "UPDATE Tenant SET TenantId = {0} WHERE TenantId = {1}",
            newId, oldId
        );

        if (rowsAffected == 0)
        {
            throw new Exception("Tenant not found.");
        }
    }


}

}