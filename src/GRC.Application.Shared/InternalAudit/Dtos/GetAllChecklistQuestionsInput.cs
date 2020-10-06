using Abp.Application.Services.Dto;
using System;

namespace GRC.InternalAudit.Dtos
{
    public class GetAllChecklistQuestionsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public int? MaxChecklistMasterIdFilter { get; set; }
		public int? MinChecklistMasterIdFilter { get; set; }

		public string QuestionFilter { get; set; }

		public string ClauseNoFilter { get; set; }



    }
}