using GlowCoreAPI.Application.Interface;
using GlowCoreAPI.Utils;
using System;


namespace GlowCoreAPI.Services.Tenant
{
    public interface ITenantService : IQueryingDefinitionDataService<GlowCoreAPI.Services.Tenant.TenantDto, int>
    {
         void UpdateTenantId(Guid oldId, Guid newId);
    }
}