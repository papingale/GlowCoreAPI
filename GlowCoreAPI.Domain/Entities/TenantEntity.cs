using GlowCoreAPI.Domain.Interfaces;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GlowCoreAPI.Domain
{
    [Table("Tenant")]
    public partial class TenantEntity : IDatabaseObject<int>
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TenantId { get; set; }
        [StringLength(36)]
        public string TenantGuid { get; set; }
        [StringLength(100)]
        public string Name { get; set; }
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
            get => TenantId;
            set => TenantId = value;
        }
    }
}