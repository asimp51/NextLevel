using GRC.CAR.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;
using System.Web.Mvc;

namespace GRC.Web.Areas.App.Models.CorrectiveActions
{
    public class CreateOrEditCorrectiveActionViewModel
    {
       public CreateOrEditCorrectiveActionDto CorrectiveAction { get; set; }

	   		public string NCSourceName { get; set;}

		public string InternalAuditScheduleAuditPurpose { get; set;}

		public string OrganizationUnitDisplayName { get; set;}

		public string DocumentManagementDocumentName { get; set;}

		public string OrganizationUnitDisplayName2 { get; set;}

		public string UserName { get; set;}

		public string OrganizationUnitDisplayName3 { get; set;}

		public string UserName2 { get; set;}

		public string UserName3 { get; set;}

		public string UserName4 { get; set;}

		public string UserName5 { get; set;}

		public string UserName6 { get; set;}

		public string UserName7 { get; set;}

		public string UserName8 { get; set;}

		public string UserName9 { get; set;}

		public string UserName10 { get; set;}

		public string UserName11 { get; set;}

		public string UserName12 { get; set;}

		public string UserName13 { get; set;}

		public string UserName14 { get; set;}

		public string OrganizationUnitDisplayName4 { get; set;}


       public List<CorrectiveActionNCSourceLookupTableDto> CorrectiveActionNCSourceList { get; set;}

public List<CorrectiveActionInternalAuditScheduleLookupTableDto> CorrectiveActionInternalAuditScheduleList { get; set;}

public List<CorrectiveActionOrganizationUnitLookupTableDto> CorrectiveActionOrganizationUnitList { get; set;}

public List<CorrectiveActionDocumentManagementLookupTableDto> CorrectiveActionDocumentManagementList { get; set;}

public List<CorrectiveActionUserLookupTableDto> CorrectiveActionUserList { get; set;}

		public List<SelectListItem> CategoryType { get; private set; } = new List<SelectListItem>
	{
		new SelectListItem { Value = "1", Text = "Audit Finding" },
		new SelectListItem { Value = "2", Text = "Customer Complaint" },
		new SelectListItem { Value = "3", Text = "Process Issue/ Failure" },
		new SelectListItem { Value = "4", Text = "Product Quality Issue/ Failure" },
		new SelectListItem { Value = "5", Text = "Design Issue"},
	    new SelectListItem { Value = "6", Text = "Service/ Delivery Issue/ failure"},
		new SelectListItem { Value = "7", Text = "Legal/ Compliance Issue"},
		new SelectListItem { Value = "8", Text = "Supply Chain Issue "},
		new SelectListItem { Value = "9", Text = "Documentation Issue "},
		new SelectListItem { Value = "10", Text = "Equipment Issue/ Failure "},
		new SelectListItem { Value = "11", Text = "HSE - Health, Safety and Environmental Issue "},
		new SelectListItem { Value = "12", Text = "HR Related (Workplace Issue) "},



	};

		public bool IsEditMode => CorrectiveAction.Id.HasValue;
    }
}