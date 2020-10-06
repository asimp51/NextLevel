using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.LookUps
{
	[Table("ManagementSystemTypes")]
    public class ManagementSystemType : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string ManagementSystemName { get; set; }
		
		public virtual string ManagementSystemShortName { get; set; }
		

    }
}