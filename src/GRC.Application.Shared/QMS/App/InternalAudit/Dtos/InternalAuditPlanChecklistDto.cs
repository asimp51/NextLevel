
using System;
using Abp.Application.Services.Dto;

namespace GRC.QMS.App.InternalAudit.Dtos
{
    public class InternalAuditPlanChecklistDto : EntityDto
    {
		public int? InternalAuditPlanId { get; set; }

		public int ChecklistId { get; set; }

        public int Type { get; set; }


    }
}