using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.InternalAudit
{
	[Table("InternalAuditScheduleDepartmentses")]
    public class InternalAuditScheduleDepartments : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }


        public virtual int InternalAuditScheduleId { get; set; }
		
		public virtual long OrganizationUnitId { get; set; }
		

    }
}