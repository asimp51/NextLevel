
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.InternalAudit.Dtos
{
    public class CreateOrEditInternalAuditPlanAuditTeamDto : EntityDto<int?>
    {

		public int InternalAuditPlanId { get; set; }
		
		
		public long AuditTeamId { get; set; }
		
		

    }
}