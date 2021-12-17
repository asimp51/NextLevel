using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.Inpection
{
	[Table("IncidentAnalysises")]
    public class IncidentAnalysis : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string Name { get; set; }
		
		public virtual string FontIcon { get; set; }
		
		public virtual string Description { get; set; }
		

    }
}