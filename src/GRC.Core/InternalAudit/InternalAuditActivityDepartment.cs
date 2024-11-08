using Abp.Organizations;
using GRC.InternalAudit;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.InternalAudit
{
    [Table("InternalAuditActivityDepartments")]
    public class InternalAuditActivityDepartment : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual long? OrganizationUnitId { get; set; }

        [ForeignKey("OrganizationUnitId")]
        public OrganizationUnit OrganizationUnitFk { get; set; }

        public virtual int InternalAuditActivityId { get; set; }

        [ForeignKey("InternalAuditActivityId")]
        public InternalAuditActivity InternalAuditActivityFk { get; set; }

    }
}