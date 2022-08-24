
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Web.Mvc;

namespace GRC.InternalAudit.Dtos
{
    public class CreateOrEditInternalAuditPlanDto : EntityDto<int?>
    {

		public int InternalAuditScheduleId { get; set; }
		
		
		public DateTime? StartDate { get; set; }
		public int ManDays { get; set; }

		public int TotalActivities { get; set; }


		public DateTime? EndDate { get; set; }

		public List<long> MemberedAuditor { get; set; }

		public List<long> MemberedAuditTeam { get; set; }

		[AllowHtml]
		public string TemplateMRM { get; set; }
	}
}