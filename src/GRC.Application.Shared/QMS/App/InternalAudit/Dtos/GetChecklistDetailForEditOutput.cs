using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using GRC.InternalAudit.Dtos;
using System.Collections.Generic;
using GRC.LookUps.Dtos;
using System.IO;

namespace GRC.QMS.App.InternalAudit.Dtos
{
    public class GetChecklistDetailForEditOutput
    {
		public CreateOrEditChecklistDetailDto ChecklistDetail { get; set; }

        public ManagementSystemTypeDto ManagementSystemType { get; set; }

		public List<ChecklistMasterDto> ChecklistMasterList{ get; set; }
		public List<ChecklistSubClauseDto> ChecklistSubClause { get; set; }

		public List<ChecklistQuestionDto> ChecklistQuestion { get; set; }

		public List<ChecklistQuestionOrganizationProcessDto> SelectedChecklistQuestionOrganizationProcess { get; set; }
	}
}