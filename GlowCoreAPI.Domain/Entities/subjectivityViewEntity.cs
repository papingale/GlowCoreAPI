using GlowCoreAPI.Domain.Interfaces;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GlowCoreAPI.Domain
{
    [Table("vwSubjectivity")]
    public partial class SubjectivityViewEntity : IDatabaseObject<int>
    {
        [Key]
        public int SubjectivityHeadId { get; set; }
        public int? SubjectivityId { get; set; }

        [StringLength(10)]
        public string BupaCode { get; set; }
        [StringLength(100)]
        public string AgentDisplayName { get; set; }
        public int? OnboardingId { get; set; }
        [StringLength(50)]
        public string AssigneeId { get; set; }
        [StringLength(100)]
        public string AssigneeName { get; set; }
        public int? OnboardingResultId { get; set; }
        public string Description { get; set; }

        public DateTime? DueDate { get; set; }

        public int? ExtendedDueDate { get; set; }

        [StringLength(20)]
        public string SubjectivityStatus { get; set; }

        [StringLength(4)]
        public string SubjectivityType { get; set; }
        [StringLength(50)]
        public string Step { get; set;  }
        [StringLength(50)]
        public string OnboardingResultStatus { get; set; }
        public DateTime? CreatedDate { get; set; }

        [StringLength(100)]
        public string CreatedBy { get; set; }

        public DateTime? UpdateDate { get; set; }

        [StringLength(100)]
        public string UpdatedBy { get; set; }

        [StringLength(50)]
        public string UpdatedById { get; set; }

        [StringLength(50)]
        public string CreatedById { get; set; }

        public int? External { get; set; }
        public int? ConductRisk { get; set; }
        public int? Condition { get; set; }
        public int? AgentId { get; set; }
        [StringLength(15)]
        public string AgentState { get; set; }

        public int? AttachmentCount { get; set; }

        public int? CommentCount { get; set; }
        public int? TaskCount { get; set; }
        public int? NoteCount { get; set; }
        public int? Published { get; set; }
        public int? ObcNotified { get; set; }
        public int? MgaNotified { get; set; }
        public int? AbmNotified { get; set; }
        public int? NotificationBatchHistoryId { get; set; }
        [StringLength(15)]
        public string OnboardingState { get; set; }
        [StringLength(36)]
        public string DynamicsRecordId { get; set; }
        [StringLength(200)]
        public string DynamicsSync { get; set; }
        public int? ApprovalCount { get; set; }
        public string SubjectivityApprovalStates { get; set; }
        [StringLength(500)]
        public string RecordLink { get; set; }
        [StringLength(500)]
        public string SharepointFolderPath { get; set; }
        public int? InLifeEventId { get; set; }
        public string TenantGuid { get; set; }
        [NotMapped]
        public int Key
        {
            get => SubjectivityHeadId;
            set => throw new NotImplementedException();
        }
    }
}
