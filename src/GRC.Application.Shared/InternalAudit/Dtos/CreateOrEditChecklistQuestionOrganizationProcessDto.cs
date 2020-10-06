
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.InternalAudit.Dtos
{
    public class CreateOrEditChecklistQuestionOrganizationProcessDto : EntityDto<int?>
    {

		public int ChecklistQuestionId { get; set; }
		
		
		public int OrganizationProcessId { get; set; }
		
		

    }
}