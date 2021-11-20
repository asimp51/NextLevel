
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.QMS.App.InternalAudit.Dtos
{
    public class CreateOrEditInternalAuditPlanChecklistDto : EntityDto<int?>
    {

		public int InternalAuditPlanId { get; set; }
		
		
		public int ChecklistId { get; set; }
		public virtual int? Type { get; set; }



	}
}