using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.MRM
{
	[Table("ManagementReviews")]
    public class ManagementReview : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual int MeetingType { get; set; }
		
		public virtual long Department { get; set; }
		
		public virtual DateTime MeetingDate { get; set; }
		
		public virtual string MeetingLocation { get; set; }
		

    }
}