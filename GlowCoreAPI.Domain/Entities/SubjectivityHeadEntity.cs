using GlowCoreAPI.Domain.Interfaces;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GlowCoreAPI.Domain
{
    [Table("SubjectivityHead")]
    public partial class SubjectivityHeadEntity : IDatabaseObject<int>
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SubjectivityHeadId { get; set; }

        public string RejectionNote { get; set; }

        public int? OnboardingResultId { get; set; }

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

        [NotMapped]
        public int Key
        {
            get => SubjectivityHeadId;
            set => SubjectivityHeadId = value;
        }
    }
}
