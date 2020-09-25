
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.InternalAudit.Dtos
{
    public class CreateOrEditInternalAuditActivityDto : EntityDto<int?>
    {

		public DateTime StartTime { get; set; }
		
		
		public DateTime EndTime { get; set; }
		
		
		[StringLength(InternalAuditActivityConsts.MaxDescriptionLength, MinimumLength = InternalAuditActivityConsts.MinDescriptionLength)]
		public string Description { get; set; }
		
		
		public int InternalAuditPlanId { get; set; }
		
		

    }
}