
using System;
using Abp.Application.Services.Dto;

namespace GRC.InternalAudit.Dtos
{
    public class InternalAuditActivityDto : EntityDto
    {
		public DateTime StartTime { get; set; }

		public DateTime EndTime { get; set; }

		public string Description { get; set; }

		public int InternalAuditPlanId { get; set; }



    }
}