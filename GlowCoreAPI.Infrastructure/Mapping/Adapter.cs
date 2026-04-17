

using GlowCoreAPI.Shared.Interfaces;

namespace GlowCoreAPI.Infrastructure.Mapping
{
    public abstract class Adapter<TDto, TEntity> : IAdapter<TDto, TEntity>
    {
        public abstract TDto Convert(TEntity entity);

        public abstract TEntity Convert(TDto dto);

        public List<TDto> Convert(List<TEntity> entities)
        {
            List<TDto> dtos = new List<TDto>();
            foreach (TEntity entity in entities)
            {
                dtos.Add(Convert(entity));
            }
            return dtos;
        }

        public List<TEntity> Convert(List<TDto> dtos)
        {
            List<TEntity> entities = new List<TEntity>();
            foreach (TDto dto in dtos)
            {
                entities.Add(Convert(dto));
            }
            return entities;
        }


        public IEnumerable<TDto> Convert(IEnumerable<TEntity> entities)
        {
            List<TDto> dtos = new List<TDto>();
            foreach (TEntity entity in entities)
            {
                dtos.Add(Convert(entity));
            }
            return dtos;
        }

        public IEnumerable<TEntity> Convert(IEnumerable<TDto> dtos)
        {
            List<TEntity> entities = new List<TEntity>();
            foreach (TDto dto in dtos)
            {
                entities.Add(Convert(dto));
            }
            return entities;
        }


        public TDto[] Convert(TEntity[] entities)
        {
            TDto[] dtos = new TDto[entities.Length];
            for (int i = 0; i < entities.Length; i++)
            {
                dtos[i] = Convert(entities[i]);
            }
            return dtos;
        }





        public TEntity[] Convert(TDto[] dtos)
        {
            TEntity[] entities = new TEntity[dtos.Length];
            for (int i = 0; i < dtos.Length; i++)
            {
                entities[i] = Convert(dtos[i]);
            }
            return entities;
        }
    }
}
