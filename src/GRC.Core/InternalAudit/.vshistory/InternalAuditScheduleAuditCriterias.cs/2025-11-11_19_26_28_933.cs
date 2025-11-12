using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.InternalAudit
{
	[Table("InternalAuditScheduleAuditCriteriases")]
    public class InternalAuditScheduleAuditCriterias : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }


        public virtual int LTAuditCriteriaId { get; set; }
		
		public virtual int InternalAuditScheduleId { get; set; }

        //[ForeignKey("InternalAuditScheduleId")]
        //public InternalAuditSchedule InternalAuditScheduleIdFk { get; set; }
    }
}