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
namespace GlowCoreAPI.Services.SubjectivityHead
{
    public class SubjectivityHeadService : QueryingDefinitionDataService<SubjectivityHeadDto, SubjectivityHeadEntity, int, GlowCoreAPIContext>, ISubjectivityHeadService
    {
        public SubjectivityHeadService(IDbContextFactory<GlowCoreAPIContext> dbContextScopeFactory,
            ICrudRepository<SubjectivityHeadEntity, int> repository,
            IAdapter<SubjectivityHeadDto, SubjectivityHeadEntity> adapter,
            IJsonQueryService<SubjectivityHeadDto,int> queryService)
            : base(dbContextScopeFactory, repository, adapter, queryService)
        {
        }

        public new List<SubjectivityHeadDto> QueryAndSort(IQueryModel queryModel, SortModel sortModel)
        {
            List<SubjectivityHeadDto> activities = base.QueryAndSort(queryModel, sortModel);

            return activities;
        }

        public new List<IDictionary<string, object>> QuerySortAndSelect(IQueryModel queryModel, SortModel sortModel, string fields, bool distinct)
        {
            List<SubjectivityHeadDto> activities = QueryAndSort(queryModel, sortModel);
            List<IDictionary<string, object>> selected = FieldSelector<SubjectivityHeadDto>.Select(activities, fields, distinct).ToList();
            return selected;
        }
    }

}
