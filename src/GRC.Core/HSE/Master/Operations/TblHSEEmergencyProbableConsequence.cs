using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.HSE.Master.Operations
{
	[Table("tblHSEEmergencyProbableConsequences")]
    public class TblHSEEmergencyProbableConsequence : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[Required]
		[StringLength(TblHSEEmergencyProbableConsequenceConsts.MaxEmergencyProbableConsequenceNameLength, MinimumLength = TblHSEEmergencyProbableConsequenceConsts.MinEmergencyProbableConsequenceNameLength)]
		public virtual string EmergencyProbableConsequenceName { get; set; }
		
		public virtual bool IsActive { get; set; }
		

    }
}