using GRC.Inspection.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.Web.Areas.App.Models.Incidents
{
    public class CreateOrEditIncidentViewModel
    {
       public CreateOrEditIncidentDto Incident { get; set; }

	   		public string UserName { get; set;}

		public string IncidentCategoryCategoryName { get; set;}

		public string IncidentSubCategoryName { get; set;}

		public string UserName2 { get; set;}

		public string UserName3 { get; set;}

		public string IncidentAnalysisName { get; set;}

		public string IncidentTreatmentName { get; set;}


       public List<IncidentUserLookupTableDto> IncidentUserList { get; set;}

public List<IncidentIncidentCategoryLookupTableDto> IncidentIncidentCategoryList { get; set;}

public List<IncidentIncidentSubCategoryLookupTableDto> IncidentIncidentSubCategoryList { get; set;}

public List<IncidentIncidentAnalysisLookupTableDto> IncidentIncidentAnalysisList { get; set;}

public List<IncidentIncidentTreatmentLookupTableDto> IncidentIncidentTreatmentList { get; set;}

		public List<SelectListItem> Events { get; private set; } = new List<SelectListItem>
	{
		new SelectListItem { Value = "1", Text = "Accident (unpleasant incident with human injury or loss of some kind)" },
		new SelectListItem { Value = "2", Text = "Near Miss (unpleasant incident with no human injury or loss)" },
		new SelectListItem { Value = "3", Text = "Observation / Dangerous situation" },
		
	};

		public List<SelectListItem> Harm { get; private set; } = new List<SelectListItem>
	{
		new SelectListItem { Value = "1", Text = "Fatality/ Death" },
		new SelectListItem { Value = "2", Text = "Major Injury" },
		new SelectListItem { Value = "3", Text = "Minor Injury /First Aid" },
		new SelectListItem { Value = "4", Text = "Illness" },
		new SelectListItem { Value = "5", Text = "Major structural failure or collapse" },
		new SelectListItem { Value = "6", Text = "Property, material, or equipment Damage" },
		new SelectListItem { Value = "7", Text = "Environmental Impact" },
		new SelectListItem { Value = "8", Text = "Reputational Loss" },
		new SelectListItem { Value = "9", Text = "Not applicable (in case of near miss)" },
	};

		public List<SelectListItem> Injured { get; private set; } = new List<SelectListItem>
	{
		new SelectListItem { Value = "1", Text = "Full time employee" },
		new SelectListItem { Value = "2", Text = "Part time employee" },
		new SelectListItem { Value = "3", Text = "Agency worker" },
		new SelectListItem { Value = "4", Text = "Contractor" },
		new SelectListItem { Value = "5", Text = "Visitor" },
		new SelectListItem { Value = "6", Text = "Pedestrian" },
		new SelectListItem { Value = "7", Text = "Other" },
		
	};
		public List<SelectListItem> EvidenceType { get; private set; } = new List<SelectListItem>
	{
		new SelectListItem { Value = "1", Text = "Position Evidence (Photos, Drawing, Sketch, Video Recording etc.)" },
		new SelectListItem { Value = "2", Text = "People Evidence (Witness statements)" },
		new SelectListItem { Value = "3", Text = "Part Evidence (Failure part or broken parts)" },
		new SelectListItem { Value = "4", Text = "Paper Evidence (Documents, Inspection report, medical reports, postmortem report, training records, calibration records, inspection and maintenance reports, test reports, operators license etc.)" },
		

	};
		public List<SelectListItem> Exposure { get; private set; } = new List<SelectListItem>
	{
		new SelectListItem { Value = "1", Text = "Struck against" },
		new SelectListItem { Value = "2", Text = "Caught between" },
		new SelectListItem { Value = "3", Text = "Fall on same level" },
		new SelectListItem { Value = "4", Text = "Fell to lower level" },
		new SelectListItem { Value = "5", Text = "Overstrain/exertion" },
		new SelectListItem { Value = "6", Text = "Caught on" },
		new SelectListItem { Value = "7", Text = "Caught in" },
		new SelectListItem { Value = "8", Text = "Struck by" },
		new SelectListItem { Value = "9", Text = "Contact with" },

	};
		public bool IsEditMode => Incident.Id.HasValue;
    }
}