

using GlowCoreAPI.Domain.Interfaces;

namespace GlowCoreAPI.Services.Tenant
{
    public class TenantDto : IBusinessObject<int>
    {
        // ✅ Required by IBusinessObject<TKey>
        public int Key
        {
            get => id;
            set => id = value;
        }

        // ✅ Existing API-facing property
        public int id { get; set; }
        public string tenantGuid { get; set; }

        public string name { get; set; }

        public DateTime? createdDate { get; set; }
        public string createdBy { get; set; }
        public DateTime? updateDate { get; set; }
        public string updatedBy { get; set; }
        public string updatedById { get; set; }
        public string createdById { get; set; }
    }
}