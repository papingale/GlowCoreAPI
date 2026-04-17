
using GlowCoreAPI.Domain.Interfaces;
using System;

namespace GlowCoreAPI.Services.SubjectivityView
{
    public class SubjectivityViewDto :IBusinessObject<int>
    {
        // ✅ Required by IBusinessObject<TKey>
        public int Key
        {
            get => id;
            set => id = value;
        }

        // ✅ Existing API contract

        public int id { get; set; }
        public int? subjectivityId { get; set; }
        public string bupaCode { get; set; }
        public string agentDisplayName { get; set; }
        public int? onboardingId { get; set; }
        public string assigneeId { get; set; }
        public string assigneeName { get; set; }
        public int? onboardingResultId { get; set; }
        public string description { get; set; }
        public DateTime? dueDate { get; set; }
        public int? extendedDueDate { get; set; }
        public string subjectivityStatus { get; set; }
        public string subjectivityType { get; set; }
        public string step { get; set; }
        public string onboardingResultStatus { get; set; }
        public DateTime? createdDate { get; set; }
        public string createdBy { get; set; }
        public DateTime? updateDate { get; set; }
        public string updatedBy { get; set; }
        public string updatedById { get; set; }
        public string createdById { get; set; }
        public int? external { get; set; }
        public int? conductRisk { get; set; }
        public int? condition { get; set; }
        public int? attachmentCount { get; set; }
        public int? commentCount { get; set; }
        public int? taskCount { get; set; }
        public int? noteCount { get; set; }
        public int? published { get; set; }
        public int? obcNotified { get; set; }
        public int? mgaNotified { get; set; }
        public int? abmNotified { get; set; }
        public int? notificationBatchHistoryId { get; set; }
        public int? agentId { get; set; }
        public string agentState { get; set; }
        
        public string onboardingState { get; set; }
        public string dynamicsRecordId { get; set; }
        public string dynamicsSync { get; set; }
        public string recordLink {  get; set; }

        public string subjectivityApprovalStates { get; set; }
        public int? approvalCount { get; set; }
        public string sharepointFolderPath { get; set; }
        public int? inLifeEventId { get; set; }
        public string tenantGuid { get; set; }
    }
}
