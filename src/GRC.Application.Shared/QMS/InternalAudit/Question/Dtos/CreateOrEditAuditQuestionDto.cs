
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.QMS.InternalAudit.Question.Dtos
{
    public class CreateOrEditAuditQuestionDto : AuditedEntityDto<int?>
    {

		public int? QuestionId { get; set; }


		public int? FindingId { get; set; }


		public string Description { get; set; }


		public string FilePath { get; set; }


		public bool ReportFinding { get; set; }


		public int? InternalAuditPlanChecklistId { get; set; }


		public int? ChecklistSubClauseId { get; set; }

		public  int? OrganizationProessId { get; set; }

		// For JSON-based checklists - use GUID instead of QuestionId
		public string QuestionGuid { get; set; }

	}

    public class CreateOrEditAuditQuestionDto1 : EntityDto<int?>
    {

        public int? QuestionId { get; set; }


        public int? FindingId { get; set; }


        public string Description { get; set; }


        public string FilePath { get; set; }


        public bool ReportFinding { get; set; }


        public int? InternalAuditPlanChecklistId { get; set; }


        public int? ChecklistSubClauseId { get; set; }

        public int? OrganizationProessId { get; set; }

        // For JSON-based checklists - use GUID instead of QuestionId
        public string QuestionGuid { get; set; }

        // For JSON-based saving - identifies if we should save to JSON
        public bool SaveToJson { get; set; }

    }

    public class CreateOrEditAuditQuestionDto2 : EntityDto<int?>
    {


        public string Description { get; set; }


    }

}