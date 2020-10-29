using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.DocumentControl
{
	[Table("DocumentFlowLines")]
    public class DocumentFlowLine : CreationAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string Comment { get; set; }
		
		public virtual long ReviewerApproverId { get; set; }
		
		public virtual string AttachedFile { get; set; }
		
		public virtual int DocumentManagementId { get; set; }
		

    }
}