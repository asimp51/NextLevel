using Abp.Application.Services.Dto;
using System;

namespace GRC.InternalAudit.Dtos
{
    public class GetAllChecklistQuestionsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public int? MaxChecklistSubClauseIdFilter { get; set; }
		public int? MinChecklistSubClauseIdFilter { get; set; }

		public string QuestionFilter { get; set; }



    }
}