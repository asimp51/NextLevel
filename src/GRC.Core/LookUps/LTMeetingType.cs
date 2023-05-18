using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.LookUps
{
	[Table("LTMeetingTypes")]
    public class LTMeetingType : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		[StringLength(LTMeetingTypeConsts.MaxMeetingTypeNameLength, MinimumLength = LTMeetingTypeConsts.MinMeetingTypeNameLength)]
		public virtual string MeetingTypeName { get; set; }
        public virtual bool IsStatic { get; set; }


    }
}