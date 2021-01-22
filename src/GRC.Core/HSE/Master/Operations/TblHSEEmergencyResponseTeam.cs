using GRC.HSE.Master.Operations;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.HSE.Master.Operations
{
	[Table("tblHSEEmergencyResponseTeams")]
    public class TblHSEEmergencyResponseTeam : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[Required]
		public virtual string Name { get; set; }
		
		[Required]
		public virtual string ContactNumber { get; set; }
		
		[Required]
		public virtual string AssignedResponsibilities { get; set; }
		

		public virtual int EmergencyTypeId { get; set; }
		
        [ForeignKey("EmergencyTypeId")]
		public TblHSEEmergencyType EmergencyTypeFk { get; set; }
		
    }
}