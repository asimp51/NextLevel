using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.QMS.App.InternalAudit
{
	[Table("InternalAuditPlanChecklists")]
    public class InternalAuditPlanChecklist : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }


        public virtual int? InternalAuditPlanId { get; set; }
        public virtual int? InternalAuditScheduleId { get; set; }

        public virtual int ChecklistId { get; set; }
		public virtual int? Type { get; set; }
        public virtual string JsonData { get; set; }

        public virtual string Processes { get; set; }

    }
}