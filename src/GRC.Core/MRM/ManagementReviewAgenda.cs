using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using System.Collections.Generic;

namespace GRC.MRM
{
	[Table("ManagementReviewAgendas")]
    public class ManagementReviewAgenda : FullAuditedEntity, IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual int ManagementReviewId { get; set; }
		
		public virtual string MeetingAgenda { get; set; }
		
		public virtual int? Progress { get; set; }

        public List<AgendaMinute> AgendaMinutes { get; set; }

    }
}