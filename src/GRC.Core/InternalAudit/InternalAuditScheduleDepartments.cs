using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using GRC.QMS.App.InternalAudit;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GRC.InternalAudit
{
	[Table("InternalAuditScheduleDepartmentses")]
    public class InternalAuditScheduleDepartments : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }


        public virtual int InternalAuditScheduleId { get; set; }
		
		public virtual long OrganizationUnitId { get; set; }
        //[ForeignKey("InternalAuditScheduleId")]
        //public InternalAuditSchedule InternalAuditScheduleIdFk { get; set; }

    }
}