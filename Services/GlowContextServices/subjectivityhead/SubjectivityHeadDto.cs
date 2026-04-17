using GlowCoreAPI.Domain.Interfaces;
using System;

namespace GlowCoreAPI.Services.SubjectivityHead
{
    public class SubjectivityHeadDto : IBusinessObject<int>
    {
        // ✅ Required by IBusinessObject<TKey>
        public int Key
    {
        get => id;
        set => id = value;
    }
    public int id { get; set; }
        public string rejectionNote { get; set; }
        public int? onboardingResultId { get; set; }
        public DateTime? createdDate { get; set; }
        public string createdBy { get; set; }
        public DateTime? updateDate { get; set; }
        public string updatedBy { get; set; }
        public string updatedById { get; set; }
        public string createdById { get; set; }
    }
}
