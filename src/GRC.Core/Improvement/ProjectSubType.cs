using GRC.Improvement;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.Improvement
{
	[Table("ProjectSubTypes")]
    public class ProjectSubType : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }


        public virtual string Title { get; set; }

        public virtual string Description { get; set; }

        public virtual int? ProjectTypeId { get; set; }
		
        [ForeignKey("ProjectTypeId")]
		public ProjectType ProjectTypeFk { get; set; }
		
    }
}