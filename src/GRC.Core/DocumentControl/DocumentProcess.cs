using GRC.DocumentControl;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.DocumentControl
{
	[Table("DocumentProcesses")]
    public class DocumentProcess : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string ProcessName { get; set; }
		
		public virtual string SectionNo { get; set; }
		

		public virtual int? DocumentManagementId { get; set; }
		
        [ForeignKey("DocumentManagementId")]
		public DocumentManagement DocumentManagementFk { get; set; }
		
    }
}