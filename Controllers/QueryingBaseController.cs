
using Microsoft.AspNetCore.Mvc;
using GlowCoreJsonQuery;
using GlowCoreJsonQuery.Helper;
using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Sort;
using GlowCoreAPI.Controllers;
using GlowCoreAPI.Domain.Interfaces;
using GlowCoreAPI.Application.Interface;
using GlowCoreAPI.Infrastructure.Pagination;
using GlowCoreAPI.Shared.Utilities;

namespace GlowCoreAPI.Base.Controllers
{

    [ApiVersion("1")]
    public abstract class QueryingBaseController<TBusinessObject, TKey> : BaseController<TBusinessObject, TKey> where TBusinessObject : IBusinessObject<TKey>, new()
    {
        protected readonly new IQueryingDataService<TBusinessObject, TKey> service;

        protected QueryingBaseController(IQueryingDataService<TBusinessObject, TKey> service)
            : base(service)
        {
            this.service = service;
        }


        protected IActionResult QueryAndSort(string q, string s, [FromQuery] int offset = 0, [FromQuery] int limit = 0)
        {
            IQueryModel queryModel = JsonModeler.DeserializeQueryModel(q);
            SortModel sortModel = JsonModeler.DeserializeSortModel(s);
            List<TBusinessObject> businessObjects = service.QueryAndSort(queryModel, sortModel);
            PagedList<TBusinessObject> paged = Pager<TBusinessObject>.ListToPagedList(businessObjects, offset, limit);
            return Ok(paged);
        }

        protected IActionResult QueryAndSort(string q, string s, int offset, int limit, bool paging, string fields, bool distinct)
        {
            IQueryModel queryModel = JsonModeler.DeserializeQueryModel(q);
            SortModel sortModel = JsonModeler.DeserializeSortModel(s);
            List<TBusinessObject> businessObjects = service.QueryAndSort(queryModel, sortModel);
            List<IDictionary<string, object>> businessObjectsSelectedFields = FieldSelector<TBusinessObject>.Select(businessObjects, fields, distinct).ToList();
            if (!paging)
            {
                return Ok(businessObjectsSelectedFields);
            }
            PagedList<IDictionary<string, object>> paged = Pager<IDictionary<string, object>>.ListToPagedList(businessObjectsSelectedFields, offset, limit);
            return Ok(paged);
        }

    }
}
