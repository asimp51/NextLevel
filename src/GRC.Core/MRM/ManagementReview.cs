using GRC.LookUps;
using Abp.Organizations;
using GRC.LookUps;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using System.Collections.Generic;

namespace GRC.MRM
{
	[Table("ManagementReviews")]
    public class ManagementReview : FullAuditedEntity , IMayHaveTenant, IMayHaveOrganizationUnit
	{
			public int? TenantId { get; set; }
        public int? LocationId { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public virtual string AutoCode { get; set; }

		public virtual string Objective { get; set; }
        public virtual string Duration { get; set; }

        public virtual DateTime StartTime { get; set; }
		
		public virtual string MeetingLocation { get; set; }

		public virtual string Signature { get; set; }

		public virtual DateTime EndTime { get; set; }
		
		public virtual bool IsNotify { get; set; }
		
		public virtual bool IsCompleted { get; set; }
		
		public virtual DateTime? NotificationDate { get; set; }
		
		public virtual DateTime? CompletedDate { get; set; }
		
		public virtual bool IsCommunicated { get; set; }
		
		public virtual int Progress { get; set; }
		
		public virtual int? Status { get; set; }
		public virtual string StatusName { get; set; }

        public virtual string TemplateMRM { get; set; }

        public virtual int ReminderTime { get; set; }
		

		public virtual int MeetingTypeId { get; set; }
		
        [ForeignKey("MeetingTypeId")]
		public LTMeetingType MeetingTypeFk { get; set; }
		
		public virtual long? OrganizationUnitId { get; set; }
		
        [ForeignKey("OrganizationUnitId")]
		public OrganizationUnit OrganizationUnitFk { get; set; }
		
		public virtual int? LTMonitoringFrequencyId { get; set; }
		
        [ForeignKey("LTMonitoringFrequencyId")]
		public LTMonitoringFrequency LTMonitoringFrequencyFk { get; set; }

        public List<ManagementReviewAgenda> ManagementReviewAgendas { get; set; }

        public List<MeetingAttendee> MeetingAttendees { get; set; }
        public List<ManagementReviewParticipant> ManagementReviewParticipants { get; set; }

        public virtual long? ConductedBy { get; set; }
        public virtual long? ChairedBy { get; set; }
        public virtual bool Recurring { get; set; }
        public virtual string RecurringDays { get; set; }

        public virtual DateTime? RecurringStartTime { get; set; }

        public virtual int? NoOfDays { get; set; }

        public virtual int? Range { get; set; }

        public virtual DateTime? RecurringEndTime { get; set; }


    }
}