using GRC.LookUps;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.LookUps
{
	[Table("LTAuditCriterias")]
    public class LTAuditCriteria : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[StringLength(LTAuditCriteriaConsts.MaxAuditCriteriaNameLength, MinimumLength = LTAuditCriteriaConsts.MinAuditCriteriaNameLength)]
		public virtual string AuditCriteriaName { get; set; }
		
		public virtual int LTAuditTypeId { get; set; }
		
	
        [ForeignKey("LTAuditTypeId")]
		public LTAuditType LTAuditTypeFk { get; set; }
		
    }
}