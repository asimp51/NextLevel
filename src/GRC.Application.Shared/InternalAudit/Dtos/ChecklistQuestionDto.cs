
using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;

namespace GRC.InternalAudit.Dtos
{
    public class ChecklistQuestionDto : EntityDto
    {
		public int ChecklistSubClauseId { get; set; }

		public string Question { get; set; }

        public int Count { get; set; }

        public List<ChecklistQuestionOrganizationProcessDto> SelectedChecklistQuestionOrganizationProcess { get; set; }

    }
}