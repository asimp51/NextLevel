
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.InternalAudit.Dtos
{
    public class CreateOrEditInternalAuditActivityDto : EntityDto<int?>
    {
		public int InternalAuditScheduleId { get; set; }
		public bool? isFinished { get; set; }

		
		public TimeSpan StartTime { get; set; }
		
		
		public TimeSpan EndTime { get; set; }

		public string StartT { get; set; }

		public virtual int? Department { get; set; }

		public string EndT { get; set; }


		[StringLength(InternalAuditActivityConsts.MaxDescriptionLength, MinimumLength = InternalAuditActivityConsts.MinDescriptionLength)]
		public string Description { get; set; }
		
		
		public int InternalAuditPlanId { get; set; }
		
		
		public DateTime DayDate { get; set; }
		public List<long> MemberedActivityAuditor { get; set; }

		public List<long> MemberedActivityAuditTeam { get; set; }


	}
}