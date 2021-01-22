using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.HSE.Master.Planning
{
	[Table("tblHSEHazardConditions")]
    public class TblHSEHazardCondition : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[Required]
		public virtual string HazardConditionName { get; set; }
		

    }
}