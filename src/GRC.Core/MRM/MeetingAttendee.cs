using GRC.MRM;
using GRC.Authorization.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.MRM
{
	[Table("MeetingAttendees")]
    public class MeetingAttendee : AuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			


		public virtual int ManagementReviewId { get; set; }
		
        [ForeignKey("ManagementReviewId")]
		public ManagementReview ManagementReviewFk { get; set; }
		
		public virtual long? UserId { get; set; }
		
        [ForeignKey("UserId")]
		public User UserFk { get; set; }
		
    }
}