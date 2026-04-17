using GlowCoreAPI.Application.Interface;
using GlowCoreAPI.Application.Querying;
using GlowCoreAPI.Domain.Interfaces;
using GlowCoreAPI.Infrastructure.Pagination;
using GlowCoreAPI.Shared.Utilities;
using GlowCoreJsonQuery.Helper;
using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Sort;
using Microsoft.AspNetCore.Mvc;

namespace GlowCoreAPI.Controllers
{
    public abstract class ViewBaseController<TBusinessObject, TKey>
        : ControllerBase
        where TBusinessObject : class, IBusinessObject<TKey>, new()
    {
        protected readonly IQueryingViewService<TBusinessObject,TKey> service;

        protected ViewBaseController(
            IQueryingViewService<TBusinessObject,TKey> service)
        {
            this.service = service;
        }

        protected IActionResult QueryAndSort(
            string q,
            string s,
            int offset = 0,
            int limit = 0)
        {
            IQueryModel queryModel = JsonModeler.DeserializeQueryModel(q);
            SortModel sortModel = JsonModeler.DeserializeSortModel(s);

            List<TBusinessObject> businessObjects =
                service.QueryAndSort(queryModel, sortModel);

            PagedList<TBusinessObject> paged =
                Pager<TBusinessObject>.ListToPagedList(
                    businessObjects, offset, limit);

            return Ok(paged);
        }

        protected IActionResult QueryAndSort(
            string q,
            string s,
            int offset,
            int limit,
            bool paging,
            string fields,
            bool distinct)
        {
            IQueryModel queryModel = JsonModeler.DeserializeQueryModel(q);
            SortModel sortModel = JsonModeler.DeserializeSortModel(s);

            List<TBusinessObject> businessObjects =
                service.QueryAndSort(queryModel, sortModel);

            List<IDictionary<string, object>> selected =
                FieldSelector<TBusinessObject>
                    .Select(businessObjects, fields, distinct)
                    .ToList();

            if (!paging)
                return Ok(selected);

            PagedList<IDictionary<string, object>> paged =
                Pager<IDictionary<string, object>>
                    .ListToPagedList(selected, offset, limit);

            return Ok(paged);
        }
    }
}