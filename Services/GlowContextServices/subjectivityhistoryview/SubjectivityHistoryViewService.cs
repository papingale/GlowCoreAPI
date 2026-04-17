using GlowCoreAPI.Utils;
using GlowCoreAPI.Models;
using GlowCoreJsonQuery.Service;
using Microsoft.EntityFrameworkCore;
using GlowCoreAPI.Infrastructure.Persistence;
using GlowCoreAPI.Infrastructure.Mapping;
using GlowCoreAPI.Domain;
using GlowCoreAPI.Shared.Interfaces;

namespace GlowCoreAPI.Services.SubjectivityHistoryView
{
    public class SubjectivityHistoryViewService : SqlQueryingViewService<SubjectivityHistoryViewDto, SubjectivityHistoryViewEntity,int>, ISubjectivityHistoryViewService
    {
        public SubjectivityHistoryViewService(IDbContextFactory<GlowCoreAPIContext> dbContextScopeFactory,
            IAdapter<SubjectivityHistoryViewDto, SubjectivityHistoryViewEntity> adapter,
            SqlQueryService<SubjectivityHistoryViewDto, SubjectivityHistoryViewEntity> sqlQueryService,
            ISqlQueryExecutor<SubjectivityHistoryViewEntity> executor)
            : base(adapter, sqlQueryService, executor)
        {
        }
    }

}