using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using System.Collections.Generic;

namespace GRC.DocumentControl
{
	[Table("DocumentManagementReviewers")]
    public class DocumentManagementReviewer : Entity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual int DocumentManagementId { get; set; }
		
		public virtual long ReviewerId { get; set; }

		public virtual bool? IsReviewed { get; set; }
		public virtual DateTime? ReviewDate { get; set; }

		[ForeignKey("DocumentManagementId")]
		public DocumentManagement DocumentManagementFk { get; set; }

	

	}
}