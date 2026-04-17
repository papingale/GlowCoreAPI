using GlowCoreAPI.Base;
using GlowCoreAPI.Utils;
using GlowCoreJsonQuery;
using System.Collections.Generic;
using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Sort;
using GlowCoreAPI.Application.Interface;
using GlowCoreAPI.Application.Querying;
namespace GlowCoreAPI.Services.SubjectivityHistoryView
{
    public interface ISubjectivityHistoryViewService : IQueryingViewService<SubjectivityHistoryViewDto,int>
    {
        List<SubjectivityHistoryViewDto> QueryAndSort(IQueryModel queryModel, SortModel sortModel, int total, bool orderfirst);
    }
}