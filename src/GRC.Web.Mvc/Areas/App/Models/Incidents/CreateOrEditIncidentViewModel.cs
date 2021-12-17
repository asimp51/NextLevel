using GRC.Inspection.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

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


	   public bool IsEditMode => Incident.Id.HasValue;
    }
}