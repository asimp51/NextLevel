
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.InternalAudit.Dtos
{
    public class CreateOrEditInternalAuditPlanAuditorDto : EntityDto<int?>
    {

		public int InternalAuditPlanId { get; set; }
		
		
		public long AuditorId { get; set; }
		
		

    }
}