using GlowCoreAPI.Domain.Interfaces;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GlowCoreAPI.Domain
{
    [Table("SubjectivityHistory")]
    public partial class SubjectivityHistoryEntity : IDatabaseObject<int>
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SubjectivityHistoryId { get; set; }

        public int? SubjectivityId { get; set; }

        public string Description { get; set; }

        public DateTime? DueDate { get; set; }

        public int? ExtendedDueDate { get; set; }

        [StringLength(20)]
        public string Status { get; set; }

        [StringLength(4)]
        public string SubjectivityType { get; set; }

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
        [StringLength(1)]
        public string Operation { get; set; }

        public int? External { get; set; }
        public int? ConductRisk { get; set; }
        public int? Condition { get; set; }
        public int? SubjectivityHeadId { get; set; }
        public int? Published { get; set; }
        [StringLength(36)]
        public string DynamicsRecordId { get; set; }
        [StringLength(200)]
        public string DynamicsSync { get; set; }
        [StringLength(500)]
        public string RecordLink { get; set; }
        [StringLength(500)]
        public string SharepointFolderPath { get; set; }
        public int? InLifeEventId { get; set; }
        public int? IsActive { get; set; }
        [NotMapped]
        public int Key
        {
            get => SubjectivityHistoryId;
            set => throw new NotImplementedException();
        }
    }
}
