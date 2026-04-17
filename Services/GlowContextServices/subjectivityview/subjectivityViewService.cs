using GlowCoreAPI.Utils;
using GlowCoreJsonQuery;
using GlowCoreAPI.Models;
using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Sort;
using Microsoft.EntityFrameworkCore;
using GlowCoreAPI.Infrastructure.Persistence;
using GlowCoreAPI.Shared.Utilities;
using GlowCoreAPI.Domain;
using GlowCoreAPI.Domain.Interfaces;
using GlowCoreAPI.Shared.Interfaces;
namespace GlowCoreAPI.Services.SubjectivityView
{
    public class SubjectivityViewService : QueryingDefinitionDataService<SubjectivityViewDto, SubjectivityViewEntity, int, GlowCoreAPIContext>, ISubjectivityViewService
    {
        public SubjectivityViewService(IDbContextFactory<GlowCoreAPIContext> dbContextScopeFactory,
            ICrudRepository<SubjectivityViewEntity, int> repository,
            IAdapter<SubjectivityViewDto, SubjectivityViewEntity> adapter,
            IJsonQueryService<SubjectivityViewDto,int> queryService)
            : base(dbContextScopeFactory, repository, adapter, queryService)
        {
        }

        public new List<SubjectivityViewDto> QueryAndSort(IQueryModel queryModel, SortModel sortModel)
        {
            List<SubjectivityViewDto> activities = base.QueryAndSort(queryModel, sortModel);

            return activities;
        }

        public new List<IDictionary<string, object>> QuerySortAndSelect(IQueryModel queryModel, SortModel sortModel, string fields, bool distinct)
        {
            List<SubjectivityViewDto> activities = QueryAndSort(queryModel, sortModel);
            List<IDictionary<string, object>> selected = FieldSelector<SubjectivityViewDto>.Select(activities, fields, distinct).ToList();
            return selected;
        }
    }

}
