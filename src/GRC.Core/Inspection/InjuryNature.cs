using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.Inspection
{
	[Table("InjuryNatures")]
    public class InjuryNature : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string InjuryNatureName { get; set; }
		
		public virtual string Description { get; set; }

        public virtual bool IsStatic { get; set; }

    }
}