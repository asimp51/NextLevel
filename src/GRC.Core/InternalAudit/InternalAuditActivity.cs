using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.InternalAudit
{
	[Table("InternalAuditActivities")]
    public class InternalAuditActivity : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual DateTime StartTime { get; set; }
		
		public virtual DateTime EndTime { get; set; }
		
		[StringLength(InternalAuditActivityConsts.MaxDescriptionLength, MinimumLength = InternalAuditActivityConsts.MinDescriptionLength)]
		public virtual string Description { get; set; }
		
		public virtual int InternalAuditPlanId { get; set; }
		

    }
}