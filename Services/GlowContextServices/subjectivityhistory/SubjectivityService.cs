using GlowCoreAPI.Utils;
using GlowCoreJsonQuery;
using System.Collections.Generic;
using System.Linq;
using GlowCoreAPI.Models;
using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Sort;
using Microsoft.EntityFrameworkCore;
using GlowCoreAPI.Infrastructure.Persistence;
using GlowCoreAPI.Shared.Utilities;
using GlowCoreAPI.Domain;
using GlowCoreAPI.Domain.Interfaces;
using GlowCoreAPI.Shared.Interfaces;
namespace GlowCoreAPI.Services.SubjectivityHistory
{
    public class SubjectivityHistoryService : QueryingDefinitionDataService<SubjectivityHistoryDto, SubjectivityHistoryEntity, int, GlowCoreAPIContext>, ISubjectivityHistoryService
    {
        public SubjectivityHistoryService(IDbContextFactory<GlowCoreAPIContext> dbContextScopeFactory,
            ICrudRepository<SubjectivityHistoryEntity, int> repository,
            IAdapter<SubjectivityHistoryDto, SubjectivityHistoryEntity> adapter,
            IJsonQueryService<SubjectivityHistoryDto,int> queryService)
            : base(dbContextScopeFactory, repository, adapter, queryService)
        {
        }

        public new List<SubjectivityHistoryDto> QueryAndSort(IQueryModel queryModel, SortModel sortModel)
        {
            List<SubjectivityHistoryDto> activities = base.QueryAndSort(queryModel, sortModel);

            return activities;
        }

        public new List<IDictionary<string, object>> QuerySortAndSelect(IQueryModel queryModel, SortModel sortModel, string fields, bool distinct)
        {
            List<SubjectivityHistoryDto> activities = QueryAndSort(queryModel, sortModel);
            List<IDictionary<string, object>> selected = FieldSelector<SubjectivityHistoryDto>.Select(activities, fields, distinct).ToList();
            return selected;
        }
    }

}
