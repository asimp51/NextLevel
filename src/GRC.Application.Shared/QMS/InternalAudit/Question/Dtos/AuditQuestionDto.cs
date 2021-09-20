
using System;
using Abp.Application.Services.Dto;

namespace GRC.QMS.InternalAudit.Question.Dtos
{
    public class AuditQuestionDto : EntityDto
    {
		public int? QuestionId { get; set; }

		public int? FindingId { get; set; }

		public string Description { get; set; }

		public string FilePath { get; set; }

		public bool ReportFinding { get; set; }

		public int? InternalAuditPlanChecklistId { get; set; }

		public int? ChecklistSubClauseId { get; set; }
		public virtual int? OrganizationProessId { get; set; }



	}
}