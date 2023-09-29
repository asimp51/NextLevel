using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using GRC.Improvement;

namespace GRC.RiskManagement
{
    [Table("ProjectRisks")]
    public class ProjectRisk : Entity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual string Title { get; set; }

        public virtual string Description { get; set; }
        public virtual int? ProjectSubTypeId { get; set; }

        [ForeignKey("ProjectSubTypeId")]
        public ProjectSubType ProjectSubTypeFk { get; set; }


    }

}
