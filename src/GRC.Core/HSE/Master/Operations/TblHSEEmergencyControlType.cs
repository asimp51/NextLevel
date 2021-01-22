using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.HSE.Master.Operations
{
	[Table("tblHSEEmergencyControlTypes")]
    public class TblHSEEmergencyControlType : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[Required]
		public virtual string EmergencyControlTypeName { get; set; }
		

    }
}