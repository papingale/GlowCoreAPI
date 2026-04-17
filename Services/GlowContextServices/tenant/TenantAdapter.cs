
using GlowCoreAPI.Models;
using GlowCoreAPI.Infrastructure.Mapping;
using GlowCoreAPI.Domain;

namespace GlowCoreAPI.Services.Tenant
{
    public class TenantAdapter : Adapter<GlowCoreAPI.Services.Tenant.TenantDto, TenantEntity>
    {
        public override TenantDto Convert(TenantEntity entity)
        {
            return new TenantDto
            {
                id = entity.TenantId,
                tenantGuid = entity.TenantGuid,
                name = entity.Name,
                createdDate = entity.CreatedDate,
                createdBy = entity.CreatedBy,
                updateDate = entity.UpdateDate,
                updatedBy = entity.UpdatedBy,
                createdById = entity.CreatedById,
                updatedById = entity.UpdatedById,
            };
        }

        public override TenantEntity Convert(TenantDto dto)
        {
            return new TenantEntity
            {
                TenantId = dto.id,
                TenantGuid = dto.tenantGuid,
                Name = dto.name,
                CreatedDate = dto.createdDate,
                CreatedBy = dto.createdBy,
                UpdateDate = dto.updateDate,
                UpdatedBy = dto.updatedBy,
                UpdatedById = dto.updatedById,
                CreatedById = dto.createdById,
            };
        }
    }
}