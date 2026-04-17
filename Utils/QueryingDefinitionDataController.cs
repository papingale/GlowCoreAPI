using GlowCoreAPI.Application.Interface;
using GlowCoreAPI.Domain.Exceptions;
using GlowCoreAPI.Domain.Interfaces;
using GlowCoreAPI.Infrastructure.Pagination;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;
namespace GlowCoreAPI.Utils
{
    public abstract class QueryingDefinitionDataController<TBusinessObject, TKey>
        : ControllerBase
        where TBusinessObject : class, IBusinessObject<TKey>, new()
    {
        protected readonly IQueryingDefinitionDataService<TBusinessObject, TKey> service;

        protected QueryingDefinitionDataController(
            IQueryingDefinitionDataService<TBusinessObject, TKey> service)
        {
            this.service = service;
        }

        protected IActionResult GetById(TKey id)
        {
            return Ok(service.GetById(id));
        }

        protected IActionResult GetAll(int offset, int limit)
        {
            var items = service.GetAll();
            var paged = Pager<TBusinessObject>
                .ListToPagedList(items, offset, limit);
            return Ok(paged);
        }

        protected IActionResult Create(TBusinessObject dto)
        {
            CheckInputAndThrowExceptionIfNull(dto);
            return Created("", service.Create(dto));
        }

        protected IActionResult BulkCreate(IEnumerable<TBusinessObject> dtos)
        {
            CheckInputAndThrowExceptionIfNull(dtos);
            return Created("", service.BulkCreate(dtos));
        }

        protected IActionResult BulkCreateAndUpdate(IEnumerable<TBusinessObject> dtos)
        {
            CheckInputAndThrowExceptionIfNull(dtos);

            foreach (var dto in dtos)
            {
                var existing = service.GetById(dto.Key);

                foreach (PropertyInfo prop in dto.GetType().GetProperties())
                {
                    var newValue = prop.GetValue(dto);
                    var oldValue = prop.GetValue(existing);

                    if (newValue == null && oldValue != null)
                        prop.SetValue(dto, oldValue);
                }
            }

            return Ok(service.BulkCreateAndUpdate(dtos));
        }

        protected IActionResult Update(TKey id, TBusinessObject dto)
        {
            CheckInputAndThrowExceptionIfNull(dto);
            return Ok(service.Update(id, dto));
        }

        protected IActionResult Delete(TKey id)
        {
            return Ok(service.Delete(id));
        }

        protected IActionResult BulkDelete(List<TKey> ids)
        {
            return Ok(service.BulkDelete(ids));
        }

        private void CheckInputAndThrowExceptionIfNull(object dto)
        {
            if (dto == null)
                throw new InputDtoIsNullException();
        }

        protected IActionResult QueryAndSort(IQueryDefinition queryDefinition)
        {
            var result = service.QueryAndSort(
                queryDefinition.QueryModel,
                queryDefinition.SortModel);

            if (!queryDefinition.Paging)
                return Ok(result);

            var paged = Pager<TBusinessObject>
                .ListToPagedList(
                    result,
                    queryDefinition.Offset,
                    queryDefinition.Limit);

            return Ok(paged);
        }


    }
}
           
        
