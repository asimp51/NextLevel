using GRC.DocumentControl;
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
		
		public virtual string SubSectionNo { get; set; }
		

		public virtual int? DocumentProcessId { get; set; }
		
        [ForeignKey("DocumentProcessId")]
		public DocumentProcess DocumentProcessFk { get; set; }
		
		public virtual int? DesignationId { get; set; }
		
        [ForeignKey("DesignationId")]
		public LTDesignation DesignationFk { get; set; }
		
    }
}