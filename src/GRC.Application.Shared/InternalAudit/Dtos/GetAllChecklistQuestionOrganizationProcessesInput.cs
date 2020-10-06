using Abp.Application.Services.Dto;
using System;

namespace GRC.InternalAudit.Dtos
{
    public class GetAllChecklistQuestionOrganizationProcessesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public int? MaxChecklistQuestionIdFilter { get; set; }
		public int? MinChecklistQuestionIdFilter { get; set; }

		public int? MaxOrganizationProcessIdFilter { get; set; }
		public int? MinOrganizationProcessIdFilter { get; set; }



    }
}