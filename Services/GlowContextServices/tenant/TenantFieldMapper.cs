using GlowCoreJsonQuery.Helper;
using System.Collections.Generic;
using GlowCoreAPI.Models;
using GlowCoreAPI.Domain;
namespace GlowCoreAPI.Services.Tenant
{
    public class TenantFieldMapper : FieldMapper<GlowCoreAPI.Services.Tenant.TenantDto, TenantEntity>
    {
        public TenantFieldMapper()
        {
            Dictionary<string, string> fieldMappings = new Dictionary<string, string>()
            {
                {"id","TenantId"},
                {"tenantGuid","TenantGuid"},
                {"name","Name"},
                {"createdDate","CreatedDate"},
                {"createdBy","CreatedBy"},
                {"updateDate","UpdateDate"},
                {"updatedBy","UpdatedBy"},
                {"updatedById","UpdatedById"},
                {"createdById","CreatedById"},
            };
            RegisterFieldMapping(fieldMappings);
        }
    }
}