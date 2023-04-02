using GRC.MOC;
using GRC.MOC;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.MOC
{
    [Table("RiskIdentifications")]
    public class RiskIdentification : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual int? ControlLimit { get; set; }

        public virtual string Remarks { get; set; }

        public virtual int? RiskCategoryId { get; set; }

        [ForeignKey("RiskCategoryId")]
        public RiskCategory RiskCategoryFk { get; set; }

        public virtual int? ManagementOfChangeId { get; set; }

        [ForeignKey("ManagementOfChangeId")]
        public ManagementOfChange ManagementOfChangeFk { get; set; }

    }
}