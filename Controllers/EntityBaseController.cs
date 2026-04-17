
using GlowCoreAPI.Application.Interface;
using GlowCoreAPI.Domain.Exceptions;
using GlowCoreAPI.Domain.Interfaces;
using GlowCoreAPI.Infrastructure.Mapping;
using GlowCoreAPI.Infrastructure.Pagination;
using GlowCoreAPI.Shared.Interfaces;
using Microsoft.AspNetCore.Mvc;


namespace GlowCoreAPI.Controllers
{
   
    [ApiVersion("1")]
    public abstract class EntityBaseController<TEntity, TDto, TKey> : ControllerBase where TEntity : IBusinessObject<TKey> where TDto : IDto
    {
        protected readonly IEntityService<TEntity, TKey> entityService;
        protected readonly IAdapter<TDto, TEntity> adapter;

        protected EntityBaseController(IEntityService<TEntity, TKey> entityService, IAdapter<TDto, TEntity> adapter)
        {
            this.entityService = entityService;
            this.adapter = adapter;
        }

        protected IActionResult GetById(TKey id)
        {
            TEntity entity = this.entityService.GetById(id);
            return Ok(adapter.Convert(entity));
        }

        protected IActionResult GetAll(int offset, int limit)
        {
            List<TEntity> entities = entityService.GetAll();
            List<TDto> dtos = adapter.Convert(entities);
            PagedList<TDto> pagedList = Pager<TDto>.ListToPagedList(dtos, offset, limit);
            return Ok(pagedList);
        }


        protected IActionResult Create(TDto dto)
        {
            CheckInputAndThrowExceptionIfNull(dto);

            TEntity entity = adapter.Convert(dto);
            TEntity entityCreated = this.entityService.Create(entity);

            return Ok(adapter.Convert(entityCreated));
        }


        protected IActionResult Update(TKey id, TDto dto)
        {
            CheckInputAndThrowExceptionIfNull(dto);

            TEntity entity = adapter.Convert(dto);
            TEntity entityToBeChanged = this.entityService.Update(id, entity);

            return Ok(adapter.Convert(entityToBeChanged));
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
            TEntity deletedItem = this.entityService.Delete(id);
            return Ok(adapter.Convert(deletedItem));
        }
    }
}
