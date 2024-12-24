using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.MRM
{
	[Table("ManagementReviewParticipants")]
    public class ManagementReviewParticipant : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual int ManagementReviewId { get; set; }
		
		public virtual int ParticipantId { get; set; }
       

    }
}