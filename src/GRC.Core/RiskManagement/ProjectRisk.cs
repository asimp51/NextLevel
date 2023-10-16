using GRC.Improvement;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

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