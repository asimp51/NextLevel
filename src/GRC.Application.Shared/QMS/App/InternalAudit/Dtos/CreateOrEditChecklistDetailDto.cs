
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using GRC.InternalAudit.Dtos;

namespace GRC.QMS.App.InternalAudit.Dtos
{
    public class CreateOrEditChecklistDetailDto : EntityDto<int?>
    {

		[Required]
		public string ChecklistName { get; set; }
		
		
		[Required]
		public string Description { get; set; }

		public List<ChecklistMasterDto> ChecklistMasterList { get; set; }

		public List<ChecklistSubClauseDto> ChecklistSubClause { get; set; }
		public List<ChecklistQuestionDto> ChecklistQuestion { get; set; }
		public List<ChecklistQuestionOrganizationProcessDto> ChecklistQuestionOrganizationProcess { get; set; }

	}
}