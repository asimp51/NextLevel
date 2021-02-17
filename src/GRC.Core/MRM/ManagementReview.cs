using GRC.LookUps;
using GRC.LookUps;
using Abp.Organizations;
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
			

		public virtual DateTime MeetingDate { get; set; }
		
		public virtual string MeetingLocation { get; set; }
		

		public virtual int MonitoringFrequencyId { get; set; }
		
        [ForeignKey("MonitoringFrequencyId")]
		public LTMonitoringFrequency MonitoringFrequencyFk { get; set; }
		
		public virtual int MeetingTypeId { get; set; }
		
        [ForeignKey("MeetingTypeId")]
		public LTMeetingType MeetingTypeFk { get; set; }
		
		public virtual long? DepartmentId { get; set; }
		
        [ForeignKey("DepartmentId")]
		public OrganizationUnit DepartmentFk { get; set; }
		
    }
}