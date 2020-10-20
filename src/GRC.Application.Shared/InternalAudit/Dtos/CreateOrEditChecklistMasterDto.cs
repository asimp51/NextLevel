
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.InternalAudit.Dtos
{
    public class CreateOrEditChecklistMasterDto : EntityDto<int?>
    {

		
		
		public int ManagementSystemTypeId { get; set; }


		public List<ChecklistMasterDto> ChecklistMasterList { get; set; }
		public List<ChecklistSubClauseDto> ChecklistSubClause { get; set; }

		public List<ChecklistQuestionDto> ChecklistQuestion { get; set; }

		public List<ChecklistQuestionOrganizationProcessDto> SelectedChecklistQuestionOrganizationProcess { get; set; }

	}

}
