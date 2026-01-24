using GRC.Inspection.Dtos;
using System.Collections.Generic;

namespace GRC.InternalAudit.Dtos
{
    public class GetAuditFindingForViewDto
    {
		public AuditFindingDto AuditFinding { get; set; }

		public string ChecklistQuestionQuestion { get; set;}
		public string AuditCriteriaName { get; set; }

        public List<IncidentFileDto> MyFiles { get; set; } = new List<IncidentFileDto>();

        public string OrganizationProcessOrganizationProcessName { get; set;}

		public string OrganizationUnitDisplayName { get; set;}

        public int NonConfirmatyFindingCount { get; set; }
        public int TotalFindingCount { get; set; }

        public string QuestionGuid { get; set; }

    }
}