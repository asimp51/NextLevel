using GRC.InternalAudit.Dtos;
using System.Collections.Generic;


using Abp.Extensions;
using GRC.Inspection.Dtos;

namespace GRC.Web.Areas.App.Models.AuditFindings
{
    public class CreateOrEditAuditFindingModalViewModel
    {
       public CreateOrEditAuditFindingDto AuditFinding { get; set; }
		public List<IncidentFileDto> MyFiles { get; set; } = new List<IncidentFileDto>();

		public string ChecklistQuestionQuestion { get; set;}

		public string OrganizationProcessOrganizationProcessName { get; set;}

		public string OrganizationUnitDisplayName { get; set;}
       
        public int? InternalAuditChecklistId { get; set; }


        public int isReportRefresh { get; set; }
        public List<AuditFindingChecklistQuestionLookupTableDto> AuditFindingChecklistQuestionList { get; set;}

public List<AuditFindingOrganizationProcessLookupTableDto> AuditFindingOrganizationProcessList { get; set;}

public List<AuditFindingOrganizationUnitLookupTableDto> AuditFindingOrganizationUnitList { get; set;}

        public List<AuditFindingOrganizationUnitLookupTableDto> Department { get; set; }

        public List<AuditFindingOrganizationUnitLookupTableDto> AuditCriteria { get; set; }
        public bool IsEditMode => AuditFinding.Id.HasValue || !string.IsNullOrEmpty(AuditFinding.FindingGuid);
    }
}