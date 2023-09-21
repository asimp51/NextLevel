using GRC.RiskManagement;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.RiskManagement
{
    [Table("RiskAppetites")]
    public class RiskAppetite : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual int? AppetiteId { get; set; }

        public virtual string Qualitative { get; set; }

        public virtual string Quantitative { get; set; }

        public virtual string Custom { get; set; }

        public virtual int? SelectedId { get; set; }
        public virtual DateTime? ActivationDate { get; set; }
        public virtual bool IsActive { get; set; }

        public virtual DateTime? PublishDate { get; set; }
        public virtual bool IsPublish { get; set; }


        public virtual decimal? SliderValue { get; set; }

        public virtual int? RiskTypeId { get; set; }

        [ForeignKey("RiskTypeId")]
        public RiskType RiskTypeFk { get; set; }

    }
}