using Abp.Application.Services.Dto;
using System;

namespace GRC.InternalAudit.Dtos
{
    public class GetAllAuditFindingsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string StandardFilter { get; set; }

		public string RequirementFilter { get; set; }

		public string FindingFilter { get; set; }

		public string EvidenceFilter { get; set; }

		public string FilePathFilter { get; set; }

		public int? MaxClassificationFilter { get; set; }
		public int? MinClassificationFilter { get; set; }


		 public string ChecklistQuestionQuestionFilter { get; set; }

		 		 public string InternalAuditScheduleAuditPurposeFilter { get; set; }

		 
    }
}