using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.HSE.Master.Operations
{
	[Table("tblHSEEmergencyProbableOccurrences")]
    public class TblHSEEmergencyProbableOccurrence : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[Required]
		public virtual string EmergencyProbableOccurrenceName { get; set; }
		

    }
}