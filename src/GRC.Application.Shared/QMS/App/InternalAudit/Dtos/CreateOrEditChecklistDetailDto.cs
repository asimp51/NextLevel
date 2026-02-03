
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

        public byte[] Bytes { get; set; }

        [Required]
		public string Description { get; set; }
        public string Jsonstring { get; set; }

        public string FilePath { get; set; }

		public virtual bool IsProcess { get; set; }
		public virtual bool IsClause { get; set; }

		/// <summary>
		/// JSON data containing the complete checklist structure
		/// </summary>
		public string JsonData { get; set; }

		/// <summary>
		/// JSON containing default report settings for this checklist template
		/// </summary>
		public string ReportSettings { get; set; }

		public List<OrganizationProcessDto> OrganizationProcesses { get; set; }

		public List<ChecklistMasterDto> ChecklistMasters { get; set; }

		public List<ChecklistSubClauseDto> ChecklistSubClauses { get; set; }
		public List<ChecklistQuestionDto> ChecklistQuestions { get; set; }
		public List<ChecklistQuestionOrganizationProcessDto> ChecklistQuestionOrganizationProcesses { get; set; }

	}
}