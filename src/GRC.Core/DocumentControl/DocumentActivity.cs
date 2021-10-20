using GRC.LookUps;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.DocumentControl
{
	[Table("DocumentActivities")]
    public class DocumentActivity : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string Activity { get; set; }
		
		public virtual string ResponsibilityName { get; set; }
		
		public virtual string Records { get; set; }
		
		public virtual string Controls { get; set; }
		
		public virtual string FilePath { get; set; }
		

		public virtual int? LTDesignationId { get; set; }
		
        [ForeignKey("LTDesignationId")]
		public LTDesignation LTDesignationFk { get; set; }
		
    }
}