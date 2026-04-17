using GlowCoreAPI.Domain.Interfaces;
using System;

namespace GlowCoreAPI.Services.SubjectivityHistoryView
{
    public class SubjectivityHistoryViewDto :IBusinessObject<int>
    {
        // ✅ Required by IBusinessObject<TKey>
        public int Key
    {
        get => Id;
        set => Id = value;
    }
        public int Id { get; set; }
        public int? subjectivityId { get; set; }
        public string origin { get; set; }
        public int? linkedId { get; set; }
        public string operation { get; set; }
        public DateTime? createdDate { get; set; }
        public string createdBy { get; set; }
        public string createdById { get; set; }
        public DateTime? updateDate { get; set; }
        public string updatedBy { get; set; }
        public string updatedById { get; set; }
        public string details { get; set; }
    }
}