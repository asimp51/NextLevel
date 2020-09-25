
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.InternalAudit.Dtos
{
    public class CreateOrEditInternalAuditActivityAuditTeamDto : EntityDto<int?>
    {

		public int InternalAuditActivityId { get; set; }
		
		
		public long AuditTeamId { get; set; }
		
		

    }
}