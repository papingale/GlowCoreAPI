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
using GlowCoreAPI.Domain.Interfaces;
using GlowCoreAPI.Shared.Interfaces;
using GlowCoreAPI.Domain;
namespace GlowCoreAPI.Services.Subjectivity
{
    public class SubjectivityService : QueryingDefinitionDataService<SubjectivityDto, SubjectivityEntity, int, GlowCoreAPIContext>, ISubjectivityService
    {
        public SubjectivityService(IDbContextFactory<GlowCoreAPIContext> dbContextScopeFactory,
            ICrudRepository<SubjectivityEntity, int> repository,
            IAdapter<SubjectivityDto, SubjectivityEntity> adapter,
            IJsonQueryService<SubjectivityDto, int> queryService)
            : base(dbContextScopeFactory, repository, adapter, queryService)
        {
        }

        public new List<SubjectivityDto> QueryAndSort(IQueryModel queryModel, SortModel sortModel)
        {
            List<SubjectivityDto> activities = base.QueryAndSort(queryModel, sortModel);

            return activities;
        }

        public new List<IDictionary<string, object>> QuerySortAndSelect(IQueryModel queryModel, SortModel sortModel, string fields, bool distinct)
        {
            List<SubjectivityDto> activities = QueryAndSort(queryModel, sortModel);
            List<IDictionary<string, object>> selected = FieldSelector<SubjectivityDto>.Select(activities, fields, distinct).ToList();
            return selected;
        }
    }

}
