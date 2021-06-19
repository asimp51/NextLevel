using GRC.Improvement;
using GRC.LookUps;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.Improvement
{
	[Table("ProjectResources")]
    public class ProjectResource : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string Description { get; set; }
		

		public virtual int? ImprovementProjectId { get; set; }
		
        [ForeignKey("ImprovementProjectId")]
		public ImprovementProject ImprovementProjectFk { get; set; }
		
		public virtual int? RequiredResouseId { get; set; }
		
        [ForeignKey("RequiredResouseId")]
		public RequiredResouse RequiredResouseFk { get; set; }
		
    }
}