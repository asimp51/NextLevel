using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace GRC.RiskManagement
{
    [Table("RiskTypeExamples")]
    public class RiskTypeExample : Entity, IMayHaveTenant
    {
        public int? TenantId { get; set; }
       
        public virtual string Example { get; set; }
       
        public virtual int? RiskTypeId { get; set; }

        [ForeignKey("RiskTypeId")]
        public RiskType RiskTypeFk { get; set; }

    }

}
