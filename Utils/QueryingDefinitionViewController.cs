using Microsoft.AspNetCore.Mvc;
using GlowCoreJsonQuery;
using GlowCoreJsonQuery.Helper;
using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Sort;
using GlowCoreAPI.Domain.Interfaces;
using GlowCoreAPI.Infrastructure.Pagination;
using GlowCoreAPI.Shared.Utilities;
using GlowCoreAPI.Application.Interface;
namespace GlowCoreAPI.Utils
{
    public class QueryingDefinitionViewController<TBusinessObject, TKey> : ControllerBase 
        where TBusinessObject : class, IBusinessObject<TKey>, new()
    {
        private readonly IQueryingDefinitionViewService<TBusinessObject,TKey> service;

        protected QueryingDefinitionViewController(IQueryingDefinitionViewService<TBusinessObject,TKey> service)
        {
            this.service = service;
        }

        protected IActionResult QueryAndSort(string q, string s, int offset = 0, int limit = 0)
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

        protected IActionResult QueryAndSort(IQueryDefinition queryDefinition)
        {
            if (queryDefinition.IsFieldSelection)
            {
                List<IDictionary<string, object>> businessObjectsSelectedFields = service.QuerySortAndSelect(queryDefinition.QueryModel, queryDefinition.SortModel, queryDefinition.Fields, queryDefinition.Distinct);
                if (!queryDefinition.Paging)
                {
                    return Ok(businessObjectsSelectedFields);
                    /*if (businessObjectsSelectedFields.Count>0)
                    {
                        return Ok(businessObjectsSelectedFields);
                    }else
                    {
                        return NotFound();
                    }*/
                }
                PagedList<IDictionary<string, object>> paged = Pager<IDictionary<string, object>>.ListToPagedList(businessObjectsSelectedFields, 
                    queryDefinition.Offset, queryDefinition.Limit);
                return Ok(paged);
                /*if (paged.TotalNumberOfElements > 0)
                {
                    return Ok(paged);
                }
                else
                {
                    return NotFound();
                }*/
            }
            else
            {
                List<TBusinessObject> businessObjects = service.QueryAndSort(queryDefinition/*.QueryModel, queryDefinition.SortModel*/);
                if (!queryDefinition.Paging)
                {
                    return Ok(businessObjects);
                    /*if (businessObjects.Count > 0)
                    {
                        return Ok(businessObjects);
                    }
                    else
                    {
                        return NotFound();
                    }*/
                }
                PagedList<TBusinessObject> paged = Pager<TBusinessObject>.ListToPagedList(businessObjects,
                    queryDefinition.Offset, queryDefinition.Limit);
                return Ok(paged);
                /*if (paged.TotalNumberOfElements > 0)
                {
                    return Ok(paged);
                }
                else
                {
                    return NotFound();
                }*/
            }
        }
    }
}