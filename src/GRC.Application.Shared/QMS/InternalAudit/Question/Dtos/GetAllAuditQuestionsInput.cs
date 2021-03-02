using Abp.Application.Services.Dto;
using System;

namespace GRC.QMS.InternalAudit.Question.Dtos
{
    public class GetAllAuditQuestionsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public int? MaxQuestionIdFilter { get; set; }
		public int? MinQuestionIdFilter { get; set; }

		public int? MaxFindingIdFilter { get; set; }
		public int? MinFindingIdFilter { get; set; }

		public string DescriptionFilter { get; set; }

		public string FilePathFilter { get; set; }

		public int ReportFindingFilter { get; set; }

		public int? MaxChecklistSubClauseIdFilter { get; set; }
		public int? MinChecklistSubClauseIdFilter { get; set; }



    }
}