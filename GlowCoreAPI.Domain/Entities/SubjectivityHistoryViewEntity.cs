using GlowCoreAPI.Domain.Interfaces;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GlowCoreAPI.Domain
{
    [Table("vwSubjectivityHistory")]
    public partial class SubjectivityHistoryViewEntity : IDatabaseObject<int>
    {
        [NotMapped]
        public int Id { get; set; }

        public int? SubjectivityId { get; set; }

        [StringLength(15)]
        public string Origin { get; set; }
        public int? LinkedId { get; set; }
        [StringLength(1)]
        public string Operation { get; set; }
        public DateTime? CreatedDate { get; set; }
        [StringLength(100)]
        public string CreatedBy { get; set; }
        [StringLength(50)]
        public string CreatedById { get; set; }

        public DateTime? UpdateDate { get; set; }

        [StringLength(100)]
        public string UpdatedBy { get; set; }

        [StringLength(50)]
        public string UpdatedById { get; set; }
        public string Details { get; set; }
        [NotMapped]
        public int Key
        {
            get => Id;
            set => throw new NotImplementedException();
        }
    }
}