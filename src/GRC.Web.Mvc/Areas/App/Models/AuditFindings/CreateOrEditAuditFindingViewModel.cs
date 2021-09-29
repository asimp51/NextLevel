using GRC.InternalAudit.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.AuditFindings
{
    public class CreateOrEditAuditFindingModalViewModel
    {
       public CreateOrEditAuditFindingDto AuditFinding { get; set; }

	   		public string ChecklistQuestionQuestion { get; set;}

		public string InternalAuditScheduleAuditPurpose { get; set;}


       public List<AuditFindingChecklistQuestionLookupTableDto> AuditFindingChecklistQuestionList { get; set;}

public List<AuditFindingInternalAuditScheduleLookupTableDto> AuditFindingInternalAuditScheduleList { get; set;}


	   public bool IsEditMode => AuditFinding.Id.HasValue;
    }
}