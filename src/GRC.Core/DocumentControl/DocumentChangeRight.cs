using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.DocumentControl
{
	[Table("DocumentChangeRights")]
    public class DocumentChangeRight : Entity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual int DocumentManagementId { get; set; }
		
		public virtual long UserId { get; set; }

		[ForeignKey("DocumentManagementId")]
		public DocumentManagement DocumentManagementFk { get; set; }

	}
}