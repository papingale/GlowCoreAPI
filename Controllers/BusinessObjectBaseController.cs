
using GlowCoreAPI.Application.Interface;
using GlowCoreAPI.Domain.Exceptions;
using GlowCoreAPI.Domain.Interfaces;
using GlowCoreAPI.Infrastructure.Pagination;
using Microsoft.AspNetCore.Mvc;


namespace GlowCoreAPI.Controllers
{
    public abstract class BaseController<TBusinessObject, TKey> : ControllerBase where TBusinessObject : IBusinessObject<TKey>
    {
        protected readonly IEntityService<TBusinessObject, TKey> service;

        protected BaseController(IEntityService<TBusinessObject, TKey> entityService)
        {
            this.service = entityService;
        }

        protected IActionResult GetById(TKey id)
        {
            TBusinessObject businessObject = this.service.GetById(id);
            return Ok(businessObject);
        }

        protected IActionResult GetAll(int offset, int limit)
        {
            List<TBusinessObject> businessObjects = service.GetAll();
            PagedList<TBusinessObject> pagedList = Pager<TBusinessObject>.ListToPagedList(businessObjects, offset, limit);
            return Ok(pagedList);
        }


        protected IActionResult Create(TBusinessObject dto)
        {
            CheckInputAndThrowExceptionIfNull(dto);

            TBusinessObject createdBusinessObject = this.service.Create(dto);

            return Created("", createdBusinessObject);
        }

        protected IActionResult BulkCreate(IEnumerable<TBusinessObject> dtos)
        {
            CheckInputAndThrowExceptionIfNull(dtos);

            IEnumerable<TBusinessObject> createdBusinessObjects = this.service.BulkCreate(dtos);
            return Created("", createdBusinessObjects);
        }

        protected IActionResult BulkCreateAndUpdate(IEnumerable<TBusinessObject> dtos)
        {
            CheckInputAndThrowExceptionIfNull(dtos);

            IEnumerable<TBusinessObject> createdOrUpdated = this.service.BulkCreateAndUpdate(dtos);
            return Ok(createdOrUpdated);
        }

        protected IActionResult Update(TKey id, TBusinessObject dto)
        {
            CheckInputAndThrowExceptionIfNull(dto);

            TBusinessObject updated = this.service.Update(id, dto);
            return Ok(updated);
        }

        private void CheckInputAndThrowExceptionIfNull(object dto)
        {
            if (dto == null)
            {
                throw new InputDtoIsNullException();
            }
        }

        protected IActionResult Delete(TKey id)
        {
            TBusinessObject deletedItem = this.service.Delete(id);
            return Ok(deletedItem);
        }

        protected IActionResult BulkDelete(List<TKey> ids)
        {
            List<TBusinessObject> deletedItems = this.service.BulkDelete(ids);
            return Ok(deletedItems);
        }
    }
}
