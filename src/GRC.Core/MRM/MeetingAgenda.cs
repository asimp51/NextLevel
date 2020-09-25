using GRC.LookUps;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.MRM
{
	[Table("MeetingAgendas")]
    public class MeetingAgendas : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[StringLength(MeetingAgendaConsts.MaxMeetingAgendaLength, MinimumLength = MeetingAgendaConsts.MinMeetingAgendaLength)]
		public virtual string MeetingAgenda { get; set; }
		

		public virtual int LTMeetingTypeId { get; set; }
		
        [ForeignKey("LTMeetingTypeId")]
		public LTMeetingType LTMeetingTypeFk { get; set; }
		
    }
}